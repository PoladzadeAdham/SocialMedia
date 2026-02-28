using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMedia.Core.Entities;

namespace SocialMedia.DataAccess.Configurations
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {

            builder.Property(p => p.Content)
               .IsRequired()
               .HasMaxLength(2000);

            // Statistik default values
            builder.Property(p => p.LikeCount)
                   .HasDefaultValue(0);

            builder.Property(p => p.CommentCount)
                   .HasDefaultValue(0);

            builder.Property(p => p.ShareCount)
                   .HasDefaultValue(0);


            builder.HasOne(x => x.User).WithMany(x => x.Posts).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x=>x.Likes).WithOne(x=>x.Post).HasForeignKey(x => x.PostId);

            builder.HasMany(x => x.Comments).WithOne(x => x.Post).HasForeignKey(x => x.PostId);



        }
    }
}
