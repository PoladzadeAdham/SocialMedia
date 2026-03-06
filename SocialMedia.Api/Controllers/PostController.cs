using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialMedia.Buisness.Dtos.PostDto;
using SocialMedia.Buisness.Services.Abstractions;
using System.Security.Claims;

namespace SocialMedia.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Member")]
    [ApiController]
    public class PostController(IPostService _postService) : ControllerBase
    {
        [HttpGet("posts-by-username/{username}")]
        public async Task<IActionResult> GetPostByUsername(string username)
        {
            var result = await _postService.GetPostsByUserName(username);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreatePostDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var result = await _postService.CreatePostAsync(dto, userId);

            return StatusCode(result.StatusCode, result);

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _postService.GetAllPostsAsync();

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _postService.GetPostAsync(id);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("my-posts")]
        public async Task<IActionResult> GetMyPosts()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized();

            var result = await _postService.GetPostsByUserId(userId);

            return StatusCode(result.StatusCode, result);
        }


        [HttpPut]
        public async Task<IActionResult> Update([FromForm] UpdatePostDto dto)
        {
            var result = await _postService.UpdatePostAsync(dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _postService.DeletePostAsync(id);

            return StatusCode(result.StatusCode, result);
        }

    }
}
