using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SocialMedia.Buisness.Dtos.TokenDto;
using SocialMedia.Buisness.Services.Abstractions;
using SocialMedia.Buisness.Services.Implementations;
using System.Text;

namespace SocialMedia.Buisness.ServiceRegistration
{
    public static class BuisnessServiceRegistration
    {

        public static IServiceCollection AddBuisnessServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddFluentValidationAutoValidation();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<ICloudinaryService, CloudinaryService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IPostLikeService, PostLikeService>();
            services.AddScoped<IUserProfileService, UserProfileService>();
            services.AddScoped<IProfileViewService, ProfileViewService>();
            services.AddScoped<IFollowService, FollowService>();

            services.AddAutoMapper(_ => { }, typeof(BuisnessServiceRegistration).Assembly);

            var jwtOptionDto = configuration.GetSection("JwtOptions").Get<JwtOptionDto>() ?? new();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; // ⭐ əlavə et
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,

                    ValidIssuer = jwtOptionDto.Issuer,
                    ValidAudience = jwtOptionDto.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptionDto.SecretKey)
                    ),
                    RoleClaimType = "Role"
                };

                // ⭐ Unauthorized zamanı redirect etməsin → 401 qaytarsın
                opt.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    }
                };
            });


            return services;
        }

    }
}
