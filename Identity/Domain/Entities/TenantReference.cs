namespace Identity.Domain.Entities
{
    public class TenantReference :AuditableEntity
    {
        public TenantReference(Guid publicTenantId, string code, string name)
        {
            PublicTenantId = publicTenantId;
            Code = code;
            Name = name;
        }

        protected TenantReference()
        {  
        }

        public Guid PublicTenantId { get;private set; }

        public string Code { get;private set; } = string.Empty;

        public string Name { get;private set; } = string.Empty;
    }
}
