using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMedia.Core.Entities;

namespace SocialMedia.DataAccess.Configurations
{
    public class FollowConfiguration : IEntityTypeConfiguration<Follow>
    {
        public void Configure(EntityTypeBuilder<Follow> builder)
        {
            builder.HasOne(x => x.Follower)
                   .WithMany(x => x.Following)
                   .HasForeignKey(x => x.FollowerId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(x=>x.Following)
                   .WithMany(x=>x.Followers)
                   .HasForeignKey(x=>x.FollowingId)
                   .OnDelete(DeleteBehavior.Restrict);



        }
    }
}
