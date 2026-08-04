namespace Notification.Application.Interfaces
{
    public interface IUnitOfWork
    {
        public IReposatory<Notifications> NotificationsResposatory { get; }
        public IReposatory<EmailTemplate> EmailTemplateResposatory { get; }

        public void Dispose();

        public Task Commite(CancellationToken cancellationToken);
    }
}
