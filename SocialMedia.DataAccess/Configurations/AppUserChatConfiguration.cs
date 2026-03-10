using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMedia.Core.Entities;

namespace SocialMedia.DataAccess.Configurations
{
    public class AppUserChatConfiguration : IEntityTypeConfiguration<AppUserChat>
    {
        public void Configure(EntityTypeBuilder<AppUserChat> builder)
        {
            builder.HasKey(x => new { x.AppUserId, x.ChatId });

            builder.HasOne(x => x.AppUser)
                   .WithMany(x => x.AppUserChats)
                   .HasForeignKey(x => x.AppUserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Chat)
                   .WithMany(x => x.AppUserChats)
                   .HasForeignKey(x => x.ChatId)
                   .OnDelete(DeleteBehavior.Cascade);




        }

    }


}
