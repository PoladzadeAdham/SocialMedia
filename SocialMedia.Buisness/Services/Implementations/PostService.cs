using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SocialMedia.Buisness.Dtos;
using SocialMedia.Buisness.Dtos.CommentDto;
using SocialMedia.Buisness.Dtos.PostDto;
using SocialMedia.Buisness.Services.Abstractions;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Repositories.Abstractions;

namespace SocialMedia.Buisness.Services.Implementations
{
    public class PostService(IPostRepository _postRepository, ICloudinaryService _cloudinaryServcice) : IPostService
    {
        public async Task<ResultDto<IEnumerable<GetPostDto>>> GetPostsByUserName(string username)
        {
            var posts = await _postRepository.GetPostsByUsername(username);

            posts = posts.OrderByDescending(p => p.CreatedDate).ToList();

            if (posts == null || !posts.Any())
                return new ResultDto<IEnumerable<GetPostDto>>()
                {
                    StatusCode = 404,
                    IsSucced = false,
                    Message = "Post tapılmadı"
                };

            var dtos = posts.Select(post => new GetPostDto
            {
                Id = post.Id,
                Content = post.Content,
                ImageUrl = post.ImageUrl,
                LikeCount = post.Likes?.Count() ?? 0,
                CommentCount = post.Comments?.Count() ?? 0,
                ShareCount = post.ShareCount,
                CreatedAt = post.CreatedDate,

                Comments = post.Comments
                .Select(c => new GetCommentDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    CreatedAt = c.CreatedDate,
                    User = new PostUserDto
                    {
                        Id = c.User.Id,
                        UserName = c.User.UserName,
                        ProfileImageUrl = c.User.Profile?.ProfileImageUrl
                    }
                })
                .ToList(),

                User = new PostUserDto
                {
                    Id = post.User.Id,
                    UserName = post.User.UserName,
                    ProfileImageUrl = post.User.Profile?.ProfileImageUrl
                }
            }).ToList();

            return new ResultDto<IEnumerable<GetPostDto>>
            {
                Data = dtos,
                StatusCode = 200,
                IsSucced = true
            };
        }


        public async Task<ResultDto> CreatePostAsync(CreatePostDto dto, string userId)
        {
            if (string.IsNullOrWhiteSpace(dto.Content))
                return new ResultDto("Post content boş ola bilməz", 400, false);

            var imageUrl = await _cloudinaryServcice.FileUploadAsync(dto.Image);

            var post = new Post
            {
                Content = dto.Content,
                ImageUrl = imageUrl,
                CreatedDate = DateTime.UtcNow,
                UserId = userId,
                LikeCount = 0,
                CommentCount = 0,
                ShareCount = 0,
            };

            await _postRepository.AddAsync(post);
            await _postRepository.SaveChangeAsync();

            return new ResultDto("Post yaradıldı", 201, true);
        }

        public async Task<ResultDto> DeletePostAsync(Guid id)
        {
            var post = await _postRepository.GetPostById(id);

            if (post == null)
                return new ResultDto("Post tapılmadı", 404, false);

            await _cloudinaryServcice.FileDeleteAsync(post.ImageUrl);

            _postRepository.Delete(post);
            await _postRepository.SaveChangeAsync();

            return new ResultDto("Post silindi", 200, true);
        }

        public async Task<ResultDto<IEnumerable<GetPostDto>>> GetAllPostsAsync()
        {
            var posts = await _postRepository.GetAllPostAsync();

            if (posts == null)
                return new ResultDto<IEnumerable<GetPostDto>>()
                {
                    StatusCode = 404,
                    IsSucced = false,
                    Message = "Post tapilmadi"
                };

            var result = posts.Select(post => new GetPostDto
            {
                Id = post.Id,
                Content = post.Content,
                ImageUrl = post.ImageUrl,
                LikeCount = post.Likes?.Count() ?? 0,
                CommentCount = post.Comments?.Count() ?? 0,
                ShareCount = post.ShareCount,
                CreatedAt = post.CreatedDate,
                User = new PostUserDto
                {
                    Id = post.User.Id,
                    UserName = post.User.UserName,
                    ProfileImageUrl = post.User.Profile?.ProfileImageUrl
                }
            });

            return new ResultDto<IEnumerable<GetPostDto>>
            {
                Data = result,
                StatusCode = 200,
                IsSucced = true
            };
        }

        public async Task<ResultDto<GetPostDto>> GetPostAsync(Guid id)
        {
            var post = await _postRepository.GetPostById(id);

            if (post == null)
                return new ResultDto<GetPostDto>()
                {
                    StatusCode = 404,
                    IsSucced = false,
                    Message = "Post tapilmadi"
                };


            var dto = new GetPostDto
            {
                Id = post.Id,
                Content = post.Content,
                ImageUrl = post.ImageUrl,
                LikeCount = post.Likes?.Count() ?? 0,
                CommentCount = post.Comments?.Count() ?? 0,
                ShareCount = post.ShareCount,
                CreatedAt = post.CreatedDate,
                User = new PostUserDto
                {
                    Id = post.User.Id,
                    UserName = post.User.UserName,
                    ProfileImageUrl = post.User.Profile?.ProfileImageUrl,
                }
            };

            return new ResultDto<GetPostDto> { Data = dto, StatusCode = 200, IsSucced = true };
        }

        public async Task<ResultDto<IEnumerable<GetPostDto>>> GetPostsByUserId(string userId)
        {
            var posts = await _postRepository.GetPostsByUserIdAsync(userId);

            if (posts == null || !posts.Any())
                return new ResultDto<IEnumerable<GetPostDto>>
                {
                    StatusCode = 404,
                    IsSucced = false,
                    Message = "Post tapilmadi"
                };

            var result = posts.Select(post => new GetPostDto
            {
                Id = post.Id,
                Content = post.Content,
                ImageUrl = post.ImageUrl,
                LikeCount = post.Likes?.Count() ?? 0,
                CommentCount = post.Comments?.Count() ?? 0,
                ShareCount = post.ShareCount,
                CreatedAt = post.CreatedDate,

                Comments = post.Comments
                .Select(c => new GetCommentDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    CreatedAt = c.CreatedDate,
                    User = new PostUserDto
                    {
                        Id = c.User.Id,
                        UserName = c.User.UserName,
                        ProfileImageUrl = c.User.Profile?.ProfileImageUrl
                    }
                })
                .ToList(),

                User = new PostUserDto
                {
                    Id = post.User.Id,
                    UserName = post.User.UserName,
                    ProfileImageUrl = post.User.Profile?.ProfileImageUrl
                }
            });

            return new ResultDto<IEnumerable<GetPostDto>>
            {
                Data = result,
                StatusCode = 200,
                IsSucced = true
            };

        }

        public async Task<ResultDto> UpdatePostAsync(UpdatePostDto dto)
        {
            var post = await _postRepository.GetByIdAsync(dto.Id);

            if (post == null)
                return new ResultDto("Post tapılmadı", 404, false);

            post.Content = dto.Content;

            if (dto.Image is { })
            {
                await _cloudinaryServcice.FileDeleteAsync(post.ImageUrl);

                var imagePath = await _cloudinaryServcice.FileUploadAsync(dto.Image);
                post.ImageUrl = imagePath;

            }


            _postRepository.Update(post);
            await _postRepository.SaveChangeAsync();

            return new ResultDto("Post yeniləndi", 200, true);
        }
    }
}
