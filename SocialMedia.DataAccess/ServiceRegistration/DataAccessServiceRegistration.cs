using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialMedia.Core.Entities;
using SocialMedia.DataAccess.Abstractions;
using SocialMedia.DataAccess.Context;
using SocialMedia.DataAccess.DataInitializer;
using SocialMedia.DataAccess.Interceptors;
using SocialMedia.DataAccess.Repositories.Abstractions;
using SocialMedia.DataAccess.Repositories.Abstractions.Generic;
using SocialMedia.DataAccess.Repositories.Implementations;
using SocialMedia.DataAccess.Repositories.Implementations.Generic;

namespace SocialMedia.DataAccess.ServiceRegistration
{
    public static class DataAccessServiceRegistration
    {
        public static IServiceCollection AddDataAcessServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<IPostLikeRepository, PostLikeRepository>();
            services.AddScoped<IUserProfileRepository, UserProfileRepository>(); 
            services.AddScoped<IFollowRepository, FollowRepository>();          

            services.AddScoped<BaseAuditableInterceptor>();
            services.AddScoped<IContextInitializer, DbContextInitializer>();

            services.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("Default"));
            });

            services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequiredLength = 5;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;

                options.User.RequireUniqueEmail = true;

            })
                .AddDefaultTokenProviders()
                .AddEntityFrameworkStores<AppDbContext>();


            return services;

        }

    }
}
