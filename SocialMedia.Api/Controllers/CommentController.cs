using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Dtos.CommentDto;
using SocialMedia.Buisness.Services.Abstractions;
using System.Security.Claims;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Member")]   
    [ApiController]
    public class CommentController(ICommentService _commentService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(CreateCommentDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var result = await _commentService.CreateCommentAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var result = await _commentService.DeleteCommentAsync(id, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetCommentsByPost(Guid postId)
        {
            var result = await _commentService.GetCommentsByPostIdAsync(postId);
            return StatusCode(result.StatusCode, result);
        }


    }
}
