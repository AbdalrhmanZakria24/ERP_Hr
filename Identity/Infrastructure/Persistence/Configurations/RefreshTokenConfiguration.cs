using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_Hr.src.Services.Identity.Infrastructure.Persistence.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Token)
                .HasMaxLength(128)
                .IsRequired();

            builder.HasIndex(c => c.Id);

            builder.HasIndex(c => c.Token);

            builder.HasOne(c=>c.ApplicationUser)
                .WithMany()
                .HasForeignKey(c=>c.ApplicationUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
