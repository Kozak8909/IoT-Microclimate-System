using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TerraKeepAPI.Data;
using TerraKeepAPI.DTOs;
using TerraKeepAPI.Interfaces;
using TerraKeepAPI.Models;

namespace TerraKeepAPI.Services
{
    public class AuthService(
        TerraKeepDbContext context,
        IPasswordHasher<UserModel> passwordHasher,
        IConfiguration configuration) : IAuthService
    {
        public async Task<AuthResponseDto> RegisterAsync(CreateUserDto createUserDto)
        {
            var username = createUserDto.Username.Trim();
            var email = createUserDto.Email.Trim().ToLowerInvariant();
            var phone = createUserDto.PhoneNumber.Trim();
            var organization = string.IsNullOrWhiteSpace(createUserDto.Organization)
                ? null
                : createUserDto.Organization.Trim();

            if (await context.Users.AnyAsync(u => u.Username == username))
            {
                throw new InvalidOperationException($"Username '{username}' is already taken.");
            }

            if (await context.Users.AnyAsync(u => u.Email == email))
            {
                throw new InvalidOperationException($"Email '{email}' is already registered.");
            }

            var user = new UserModel(
                Guid.NewGuid(),
                username,
                email,
                phone,
                string.Empty,
                organization,
                DateTimeOffset.UtcNow);

            user.PasswordHash = passwordHasher.HashPassword(user, createUserDto.Password);
            context.Users.Add(user);

            return await IssueSessionAsync(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginUserDto loginUserDto)
        {
            var username = loginUserDto.Username.Trim();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user is null)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginUserDto.Password);
            if (verification == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Invalid username or password.");
            }

            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = passwordHasher.HashPassword(user, loginUserDto.Password);
            }

            return await IssueSessionAsync(user);
        }

        public async Task<bool> LogoutAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return false;
            }

            var hashedRefreshToken = HashRefreshToken(refreshToken);

            var storedToken = await context.RefreshTokens.FirstOrDefaultAsync(r => r.HashedRefreshToken == hashedRefreshToken);
            if (storedToken is null || storedToken.RevokedAt is not null)
            {
                return false;
            }

            storedToken.RevokedAt = DateTimeOffset.UtcNow;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                throw new UnauthorizedAccessException("Refresh token is invalid or expired.");
            }

            var hashedRefreshToken = HashRefreshToken(refreshToken);

            var storedToken = await context.RefreshTokens.FirstOrDefaultAsync(r => r.HashedRefreshToken == hashedRefreshToken);
            if (storedToken is null || storedToken.RevokedAt is not null || storedToken.ExpiresAt <= DateTimeOffset.UtcNow)
            {
                throw new UnauthorizedAccessException("Refresh token is invalid or expired.");
            }

            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == storedToken.UserId)
                ?? throw new UnauthorizedAccessException("User account no longer exists.");

            storedToken.RevokedAt = DateTimeOffset.UtcNow;

            return await IssueSessionAsync(user);
        }

        private async Task<AuthResponseDto> IssueSessionAsync(UserModel user)
        {
            var now = DateTimeOffset.UtcNow;
            var accessTokenMinutes = configuration.GetValue("Jwt:AccessTokenMinutes", 15);
            var refreshTokenDays = configuration.GetValue("Jwt:RefreshTokenDays", 7);

            var accessExpiresAt = now.AddMinutes(accessTokenMinutes);
            var accessToken = GenerateAccessToken(user, accessExpiresAt);
            var refreshToken = GenerateRefreshToken();
            var hashedRefreshToken = HashRefreshToken(refreshToken);

            context.RefreshTokens.Add(new RefreshModel(
                user.Id,
                hashedRefreshToken,
                now.AddDays(refreshTokenDays),
                null));

            await context.SaveChangesAsync();

            return new AuthResponseDto(
                accessToken,
                refreshToken,
                accessExpiresAt,
                UserDto.FromModel(user));
        }

        private string GenerateAccessToken(UserModel user, DateTimeOffset expiresAt)
        {
            var key = configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT signing key ('Jwt:Key') is not configured.");
            var issuer = configuration["Jwt:Issuer"] ?? "TerraKeepAPI";
            var audience = configuration["Jwt:Audience"] ?? "TerraKeepApp";

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt.UtcDateTime,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(128);
            return Base64UrlEncoder.Encode(bytes);
        }

        private static string HashRefreshToken(string refreshToken)
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
        }
    }
}
