
using Microsoft.OpenApi.Models;
using SocialMedia.Api.Hubs;
using SocialMedia.Api.Middlewares;
using SocialMedia.Buisness.ServiceRegistration;
using SocialMedia.DataAccess.Abstractions;
using SocialMedia.DataAccess.ServiceRegistration;
using System.Threading.Tasks;

namespace SocialMedia.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddHttpContextAccessor();

            builder.Services.AddSignalR(opt =>
            {
                opt.EnableDetailedErrors = true;
            });

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "My API",
                    Version = "v1"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT token daxil edin: **Bearer {token}**"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
            });


            builder.Services.AddDataAcessServices(builder.Configuration);
            builder.Services.AddBuisnessServices(builder.Configuration);

            var app = builder.Build();

            var scope = app.Services.CreateScope();

            var initializer = scope.ServiceProvider.GetRequiredService<IContextInitializer>();
            await initializer.InitDatabaseAsync();

            app.UseMiddleware<GlobalExceptionHandler>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.MapHub<ChatHub>("/chatHub");

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
