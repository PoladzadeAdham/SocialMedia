using SocialMedia.Buisness.Dtos.PostDto;

namespace SocialMedia.Buisness.Dtos.CommentDto
{
    public class GetCommentDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }

        public PostUserDto User { get; set; }


    }
}
