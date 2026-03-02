using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.CommentDto;
using SocialMedia.Buisness.Dtos.PostDto;
using SocialMedia.Buisness.Services.Abstractions;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions;

namespace SocialMedia.Buisness.Services.Implementations
{
    public class CommentService(ICommentRepository _commentRepository) : ICommentService
    {
        public async Task<ResultDto> CreateCommentAsync(CreateCommentDto dto, string userId)
        {
            if (string.IsNullOrWhiteSpace(dto.Content))
                return new ResultDto("Comment content boş ola bilməz", 400, false);

            var comment = new Comment
            {
                Content = dto.Content,
                PostId = dto.PostId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveChangeAsync();

            return new ResultDto("Comment yaradıldı", 201, true);
        }

        public async Task<ResultDto> DeleteCommentAsync(Guid commentId, string userId)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);

            if (comment == null)
                return new ResultDto("Comment tapılmadı", 404, false);

            if (comment.UserId != userId)
                return new ResultDto("Bu comment-i silmək icazən yoxdur", 403, false);

            _commentRepository.Delete(comment);
            await _commentRepository.SaveChangeAsync();

            return new ResultDto("Comment silindi", 200, true);
        }

        public async Task<ResultDto<IEnumerable<GetCommentDto>>> GetCommentsByPostIdAsync(Guid postId)
        {
            var comments = await _commentRepository.GetCommentsByPostIdAsync(postId);

            if (!comments.Any())
                return new ResultDto<IEnumerable<GetCommentDto>>
                {
                    StatusCode = 404,
                    Message = "Koment yoxdur",
                    IsSucced = false
                };

            var result = comments.Select(c => new GetCommentDto
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                User = new PostUserDto
                {
                    Id = c.User.Id,
                    UserName = c.User.UserName,
                    ProfileImageUrl = c.User.Profile?.ProfileImageUrl
                }
            });

            return new ResultDto<IEnumerable<GetCommentDto>>
            {
                Data = result,
                StatusCode = 200,
                IsSucced = true
            };

        }
    }
}
