using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Notification.Infrastructure.NotificationDB.Configuration
{
    public class EmailTemplateConfigration : IEntityTypeConfiguration<EmailTemplate>
    {
        public void Configure(EntityTypeBuilder<EmailTemplate> builder)
        {
            builder.HasIndex(x => x.PublicId)
                .IsUnique();

            builder.HasIndex(x => new
            {
                x.TenantId,
                x.Name
            }).IsUnique();
        }
    }
}
