using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Dtos.UserProfileDto;
using SocialMedia.Buisness.Services.Abstractions;
using System.Security.Claims;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Member")]
    public class UserProfileController(IUserProfileService _userProfileService, IProfileViewService _profileViewService) : ControllerBase
    {

        [HttpGet("all-profiles")]
        public async Task<IActionResult> GetAllProfiles()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userProfileService.GetAllProfilesAsync(userId);

            if (!result.IsSucced)
                return NotFound(new { message = result.Message });

            return Ok(result);
        }

        [HttpGet("header")]
        public async Task<IActionResult> GetProfileHeader()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _profileViewService.GetProfileHeaderAsync(userId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("header-by-username")]
        public async Task<IActionResult> GetProfileHeaderByUsername(string username)
        {
            var result = await _profileViewService.GetProfileHeaderByUsernameAsync(username);

            return StatusCode(result.StatusCode, result);

        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userProfileService.GetProfileAsync(userId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfileByUserId(string userId)
        {
            var result = await _userProfileService.GetProfileAsync(userId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProfile([FromForm] CreateUserProfileDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _userProfileService.CreateProfileAsync(userId, dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfileDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userProfileService.UpdateProfileAsync(userId, dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userProfileService.DeleteProfileAsync(userId);

            return StatusCode(result.StatusCode, result);
        }


        // ===============================
        // UPDATE ACCOUNT SETTINGS
        // ===============================
        [HttpPut("account-settings")]
        public async Task<IActionResult> UpdateAccountSettings(
            [FromBody] UpdateAccountSettingsDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userProfileService
                .UpdateAccountSettingsAsync(userId, dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("account-settings")]
        public async Task<IActionResult> GetAccountSettings()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userProfileService.GetAccountSettingsAsync(userId);

            return StatusCode(result.StatusCode, result);

        }

        // ===============================
        // UPDATE SOCIAL MEDIA LINKS
        // ===============================
        [HttpPut("social-links")]
        public async Task<IActionResult> UpdateSocialMedia(
            [FromBody] UpdateSocialMediaDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userProfileService
                .UpdateSocialMediaAsync(userId, dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("social-links")]
        public async Task<IActionResult> GetSocailMedia()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _userProfileService.GetSocialMediaAsync(userId);

            return StatusCode(result.StatusCode, result);

        }

    }
}
