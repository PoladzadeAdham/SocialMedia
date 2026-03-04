using SocialMedia.Buisness.Dtos.CommentDto;

namespace SocialMedia.Buisness.Dtos.PostDto
{
    public class GetPostDto
    {
        public Guid Id { get; set; }

        public string Content { get; set; }
        public string ImageUrl { get; set; }

        // Statistik məlumatlar
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public int ShareCount { get; set; }

        public DateTime CreatedAt { get; set; }

        // Post sahibi
        public PostUserDto User { get; set; }
        public ICollection<GetCommentDto> Comments { get; set; } = new List<GetCommentDto>();

    }
}
