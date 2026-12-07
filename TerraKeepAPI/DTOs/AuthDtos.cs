namespace TerraKeepAPI.DTOs
{
    public sealed record AuthResponseDto(string accessToken, string refreshToken, DateTimeOffset expiresAt, UserDto userDto);
    public sealed record RefreshTokenDto(string refreshToken) {
        public string RefreshToken { get; set; } = refreshToken;   
    };
}