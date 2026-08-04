namespace Notification.Domain.Entities
{
    public class EmailTemplate :AuditableEntity
    {
        public string Name { get; private set; } =string.Empty;

        public string Subject { get; private set; } = string.Empty;

        public string Body { get; private set; } = string.Empty;
        public string? Description { get; private set; } 
        public Guid TenantId { get; private set; }

        public bool IsActive { get; private set; } = true;

        protected EmailTemplate()
        {
        }

        public EmailTemplate(string name, string subject, string body,string? description, Guid tenantId)
        {
            Name = name;
            Subject = subject;
            Body = body;
            Description = description;
            TenantId = tenantId;
        }
    }
}
