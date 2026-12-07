using TerraKeepAPI.DTOs;
using TerraKeepAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TerraKeepAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> RegisterAsync(CreateUserDto createUserDto)
        {
            var result = await authService.RegisterAsync(createUserDto);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> LoginAsync(LoginUserDto loginUserDto)
        {
            var result = await authService.LoginAsync(loginUserDto);
            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto refreshTokenDto)
        {
            var result = await authService.RefreshTokenAsync(refreshTokenDto.RefreshToken);
            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> LogoutAsync(RefreshTokenDto refreshTokenDto)
        {
            await authService.LogoutAsync(refreshTokenDto.RefreshToken);
            return Ok();
        }
    }
}