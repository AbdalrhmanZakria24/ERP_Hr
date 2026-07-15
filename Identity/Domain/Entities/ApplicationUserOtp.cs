namespace Identity.Domain.Entities
{
    public class ApplicationUserOtp : AuditableEntity
    {
        public string UserId { get; private set; } = default!;
        public ApplicationUser User { get; private set; } = default!;
        public string Code { get; private set; } = default!;
        public DateTime ExpiresOnUtc { get; private set; }
        public bool IsUsed { get; private set; }
        public Guid TenantId { get; private set; }

        protected ApplicationUserOtp() { }

        public ApplicationUserOtp(string userId, string code, Guid tenantId, DateTime expirOn)
        {
            UserId = userId;
            TenantId = tenantId;
            Code = code;
            ExpiresOnUtc = expirOn;
            CreatedOnUtc = DateTime.UtcNow;
            IsUsed = false;
        }

        public void Disable() => IsUsed = true;
    }
}
