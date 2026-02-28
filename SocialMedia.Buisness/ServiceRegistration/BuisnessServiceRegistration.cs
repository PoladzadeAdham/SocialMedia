using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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

            services.AddAutoMapper(_ => { }, typeof(BuisnessServiceRegistration).Assembly);

            var jwtOptionDto = configuration.GetSection("JwtOptions").Get<JwtOptionDto>() ?? new();

            services.AddAuthentication(config =>
            {
                config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,

                    ValidIssuer = jwtOptionDto.Issuer,
                    ValidAudience = jwtOptionDto.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptionDto.SecretKey)),
                    RoleClaimType = "Role"
                };

            });


            return services;
        }

    }
}
