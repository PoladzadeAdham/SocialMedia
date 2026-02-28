using SocialMedia.Buisness.Dtos.TokenDto;
using System.Security.Claims;

namespace SocialMedia.Buisness.Services.Abstractions
{
    public interface IJwtService
    {
        AccessTokenDto CreateAccessToken(List<Claim> claims);
    }
}
