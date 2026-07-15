using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserOtpConfigration : IEntityTypeConfiguration<ApplicationUserOtp>
    {
        public void Configure(EntityTypeBuilder<ApplicationUserOtp> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.PublicId);
            builder.HasIndex(x => x.Code);
            builder.HasIndex(x => x.IsUsed);

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
