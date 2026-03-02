using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Dtos.UserDto;
using SocialMedia.Buisness.Services.Abstractions;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService _service, IJwtService _jwtService) : ControllerBase
    {

        [HttpPost("[action]")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _service.RegisterAsync(dto);

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _service.LoginAsync(dto);

            return Ok(result);
        }


        [HttpPost("[action]")]
        public async Task<IActionResult> RefreshToken([FromBody] string token)
        {
            var result = await _service.RefreshTokenAsync(token);

            return Ok(result);
        }

    }
}
