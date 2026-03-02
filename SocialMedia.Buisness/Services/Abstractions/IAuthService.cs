using SocialMedia.Buisness.Dtos.UserDto;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.TokenDto;

namespace SocialMedia.Buisness.Services.Abstractions
{
    public interface IAuthService
    {
        Task<ResultDto> RegisterAsync(RegisterDto dto);
        Task<ResultDto<AccessTokenDto>> LoginAsync(LoginDto loginDto);
        Task<ResultDto<AccessTokenDto>> RefreshTokenAsync(string refreshToken);

    }
}
