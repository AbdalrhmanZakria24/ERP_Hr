namespace Notification.Infrastructure.UnitOfWork
{
    public class UnitOfWork :IUnitOfWork
    {
        private readonly NotificationDBContext _dBContext;

        public UnitOfWork(IReposatory<Notifications> NotificationsResposatory,
            IReposatory<EmailTemplate> EmailTemplateResposatory,
            NotificationDBContext dBContext)
        {
            this.NotificationsResposatory = NotificationsResposatory;
            this.EmailTemplateResposatory = EmailTemplateResposatory;
            _dBContext = dBContext;
        }

        public IReposatory<Notifications> NotificationsResposatory { get; }
        public IReposatory<EmailTemplate> EmailTemplateResposatory { get; }

        public void Dispose()=>_dBContext.Dispose();

        public async Task Commite(CancellationToken cancellationToken)
        {
            await _dBContext.SaveChangesAsync(cancellationToken);
        }
    }
}
