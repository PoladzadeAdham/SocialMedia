using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Services.Abstractions;
using System.Security.Claims;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FollowController(IFollowService _followService) : ControllerBase
    {
        [HttpPost("{followingId}")]
        public async Task<IActionResult> Follow(string followingId)
        {
            var followerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _followService.FollowAsync(followerId, followingId);

            return StatusCode(result.StatusCode, result);
        }

        // DELETE: api/Follow/{followingId}
        [HttpDelete("{followingId}")]
        public async Task<IActionResult> Unfollow(string followingId)
        {
            var followerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _followService.UnfollowAsync(followerId, followingId);

            return StatusCode(result.StatusCode, result);
        }

        // GET: api/Follow/is-following/{followingId}
        [HttpGet("is-following/{followingId}")]
        public async Task<IActionResult> IsFollowing(string followingId)
        {
            var followerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _followService.IsFollowingAsync(followerId, followingId);

            return StatusCode(result.StatusCode, result);
        }


    }
}
