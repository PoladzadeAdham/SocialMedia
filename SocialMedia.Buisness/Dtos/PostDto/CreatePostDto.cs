using Microsoft.AspNetCore.Http;

namespace SocialMedia.Buisness.Dtos.PostDto
{
    public class CreatePostDto
    {
        public string Content { get; set; }

        public IFormFile Image { get; set; }
    }
}
