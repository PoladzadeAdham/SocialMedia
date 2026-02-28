using Microsoft.AspNetCore.Http;

namespace SocialMedia.Buisness.Dtos.PostDto
{
    public class UpdatePostDto
    {
        public Guid Id { get; set; }

        public string Content { get; set; }

        public IFormFile? Image { get; set; }
    }
}
