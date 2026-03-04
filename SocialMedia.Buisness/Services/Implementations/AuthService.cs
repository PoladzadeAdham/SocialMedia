using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SocialMedia.Buisness.Dtos.TokenDto;
using SocialMedia.Buisness.Dtos.UserDto;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Exceptions;
using SocialMedia.Buisness.Services.Abstractions;
using SocialMedia.Core.Entities;
using SocialMedia.Core.Enums;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using SocialMedia.DataAccess.Repositories.Abstractions;

namespace SocialMedia.Buisness.Services.Implementations
{
    public class AuthService(UserManager<AppUser> _userManager, IMapper _mapper, IJwtService _jwtService, IUserProfileRepository _userProfileRepository) : IAuthService
    {
        public async Task<ResultDto<AccessTokenDto>> LoginAsync(LoginDto loginDto)
        {

            var user = await _userManager.FindByNameAsync(loginDto.EmailOrUsername);

            if (user == null)
            {
                user = await _userManager.FindByEmailAsync(loginDto.EmailOrUsername);

                if (user is null)
                {
                    throw new LoginException();
                }

            }

            var isTruePassword = await _userManager.CheckPasswordAsync(user, loginDto.Password);

            if (isTruePassword is false)
                throw new LoginException();

            AccessTokenDto tokenResult = await _getAccessToken(user);

            return new(tokenResult);

        }

        private async Task<AccessTokenDto> _getAccessToken(AppUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            List<Claim> claims = new()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim("Username",user.UserName),
                new Claim("Email", user.Email),
                new Claim("Fullname", user.Fullname),
                new Claim("Role", roles.First())
            };

            var tokenResult = _jwtService.CreateAccessToken(claims);

            user.RefreshToken = tokenResult.RefreshToken;
            user.RefreshTokenExpiredDate = tokenResult.RefreshTokenExpirationDate;

            await _userManager.UpdateAsync(user);
            return tokenResult;
        }

        public async Task<ResultDto<AccessTokenDto>> RefreshTokenAsync(string refreshToken)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x=>x.RefreshToken == refreshToken && x.RefreshTokenExpiredDate > DateTime.UtcNow);

            if(user is null)
                throw new LoginException();

            var newToken = await _getAccessToken(user);

            return new(newToken);

        }

        public async Task<ResultDto> RegisterAsync(RegisterDto dto)
        {
            var isExistEmail = await _userManager.Users.AnyAsync(x => x.Email!.ToLower() == dto.Email.ToLower());

            if (isExistEmail)
            {
                throw new AlreadyExistException("This mail is already exist");
            }

            var isExistUserName = await _userManager.Users.AnyAsync(x => x.UserName!.ToLower() == dto.Username.ToLower());

            if (isExistUserName)
                throw new AlreadyExistException("This username is already exist");

            var appUser = _mapper.Map<AppUser>(dto);

            var result = await _userManager.CreateAsync(appUser, dto.Password);

            UserProfile userProfile = new()
            {
                User = appUser,
            };

            await _userProfileRepository.AddAsync(userProfile);
            await _userProfileRepository.SaveChangeAsync();

            if (!result.Succeeded)
            {
                string message = string.Join(',', result.Errors.Select(x => x.Description));

                throw new RegisterException(message);
            }

            await _userManager.AddToRoleAsync(appUser, IdentityRoles.Member.ToString());

            return new();

        }
    }
}
