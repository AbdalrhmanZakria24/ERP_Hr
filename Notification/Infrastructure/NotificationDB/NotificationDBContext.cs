namespace Notification.Infrastructure.NotificationDB
{
    public class NotificationDBContext :DbContext
    {
        public NotificationDBContext(DbContextOptions<NotificationDBContext> options):base(options)
        { 
        }

        public DbSet<Notifications> notifications { get; set; }
        public DbSet<EmailTemplate> emailTemplates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(NotificationDBContext).Assembly);
        }
    }
}
