using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialMedia.Core.Entities;

namespace SocialMedia.DataAccess.Configurations
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.Property(p => p.FirstName)
              .IsRequired()
              .HasMaxLength(100);

            builder.Property(p => p.LastName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.City)
                   .HasMaxLength(100);

            builder.Property(p => p.State)
                   .HasMaxLength(100);

            builder.Property(p => p.Country)
                   .HasMaxLength(100);

            builder.Property(p => p.Gender)
                   .HasMaxLength(100);

            builder.Property(p => p.MaritalStatus)
                   .HasMaxLength(100);

            builder.Property(p => p.Address)
                   .HasMaxLength(250);

            // =========================
            // Relationships (1 - 1)
            // =========================

            builder.HasOne(p => p.User)
                   .WithOne(u => u.Profile)
                   .HasForeignKey<UserProfile>(p => p.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint (1 user = 1 profile)
            builder.HasIndex(p => p.UserId)
                   .IsUnique();

            builder
                .Property(x => x.Languages)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions)null)
                );


        }
    }
}
