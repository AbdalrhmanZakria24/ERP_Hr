using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Notification.Infrastructure.NotificationDB.Configuration
{
    public class NotificationCOnfiguration : IEntityTypeConfiguration<Notifications>
    {
        public void Configure(EntityTypeBuilder<Notifications> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.PublicId, x.TenantId });

            builder.HasIndex(x => x.PublicId)
                .IsUnique();

            builder.HasIndex(x => x.ReceiverId);
            builder.HasIndex(x => x.TenantId);
            builder.HasIndex(x => x.IsRead);
            builder.HasIndex(x => x.CreatedOnUtc);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => new
            {
                x.TenantId,
                x.ReceiverId,
                x.IsRead
            });
            builder.HasIndex(x => new
            {
                x.ReceiverId,
                x.CreatedOnUtc
            });
            builder.HasIndex(x => new
            {
                x.TenantId,
                x.ReceiverId,
                x.Type,
                x.ReferenceId
            });
        }
    }
}
