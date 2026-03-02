using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.CommentDto;

namespace SocialMedia.Buisness.Services.Abstractions
{
    public interface ICommentService
    {

        Task<ResultDto> CreateCommentAsync(CreateCommentDto dto, string userId);
        Task<ResultDto> DeleteCommentAsync(Guid commentId, string userId);
        Task<ResultDto<IEnumerable<GetCommentDto>>> GetCommentsByPostIdAsync(Guid postId);
    }
}
