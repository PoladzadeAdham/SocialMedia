namespace SocialMedia.Buisness.Dtos.CommentDto
{
    public class CreateCommentDto
    {
        public string Content { get; set; }
        public Guid PostId { get; set; }
    }
}
