using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.PostDto;
using SocialMedia.Core.Entities;

namespace SocialMedia.Buisness.Services.Abstractions
{
    public interface IPostService
    {
        Task<ResultDto<GetPostDto>> GetPostAsync(Guid id);
        Task<ResultDto<IEnumerable<GetPostDto>>> GetAllPostsAsync();
        Task<ResultDto> CreatePostAsync(CreatePostDto dto, string userId);
        Task<ResultDto> UpdatePostAsync(UpdatePostDto dto);
        Task<ResultDto> DeletePostAsync(Guid id);
        Task<ResultDto<IEnumerable<GetPostDto>>> GetPostsByUserId(string userId);
        Task<ResultDto<IEnumerable<GetPostDto>>> GetPostsByUserName(string username);

    }
}
