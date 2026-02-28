using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMedia.Core.Entities;

namespace SocialMedia.DataAccess.Configurations
{
    public class PostLikeConfiguration : IEntityTypeConfiguration<PostLike>
    {
        public void Configure(EntityTypeBuilder<PostLike> builder)
        {
            // Like -> User (Many-to-One)
            builder.HasOne(l => l.User)
                   .WithMany(x=>x.PostLike) // AppUser içində PostLikes collection yoxdursa
                   .HasForeignKey(l => l.UserId)
                   .OnDelete(DeleteBehavior.Restrict);


            // Like -> Post (Many-to-One)
            builder.HasOne(l => l.Post)
                   .WithMany(p => p.Likes)
                   .HasForeignKey(l => l.PostId)
                   .OnDelete(DeleteBehavior.Cascade);

            // =========================
            // UNIQUE Like (çox vacib)
            // 1 user 1 posta 1 dəfə like
            // =========================
            builder.HasIndex(l => new { l.UserId, l.PostId })
                   .IsUnique();
        }
    }
}
