namespace Identity.Domain.Entities
{
    public class RefreshToken : AuditableEntity
    {
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser ApplicationUser { get; set; } = default!;
        public string Token { get; private set; } = string.Empty;
        public DateTimeOffset ExpiresOnUtc { get; private set; }
        public bool IsRevoked { get; private set; }
        public Guid TenantId { get; private set; }

        protected RefreshToken()
        {
        }

        public RefreshToken(string userId, string token, Guid tenantId, DateTimeOffset expiresOnUtc)
        {
            ApplicationUserId = userId;
            TenantId = tenantId;
            Token = token;
            ExpiresOnUtc = expiresOnUtc;
        }

        public void Disable() => IsRevoked = false;
        public void Enable() => IsRevoked = true;

    }
}
