using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Services.Abstractions;
using System.Security.Claims;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles ="Member")]
    [ApiController]
    public class PostLikeController(IPostLikeService _postLikeService) : ControllerBase
    {
        [HttpPost("{postId}")]
        public async Task<IActionResult> ToggleLike(Guid postId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var result = await _postLikeService.ToggleLikeAsync(postId, userId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetPostLikes(Guid postId)
        {
            var result = await _postLikeService.GetPostLikesAsync(postId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("count/{postId}")]
        public async Task<IActionResult> GetLikeCount(Guid postId)
        {
            var result = await _postLikeService.GetPostLikeCountAsync(postId);
            return StatusCode(result.StatusCode, result);
        }


    }
}
