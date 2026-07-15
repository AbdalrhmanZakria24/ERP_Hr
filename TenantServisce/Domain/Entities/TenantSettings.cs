namespace TenantServisce.Domain.Entities
{
    public class TenantSettings : AuditableEntity
    {
        public int TenantId { get; set; }
        public Tenant tenant { get; set; } = default!;

        public string TimeZone { get; private set; } = "UTC";
        public string Language { get; private set; } = "en";
        public string Currency { get; private set; } = "USD";
    }
}
