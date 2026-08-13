using TenantServisce.Domain.Events;

namespace TenantServisce.Domain.Entities
{
    public class Tenant : AuditableEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string Code { get; private set; } = string.Empty;
        public string? LogoUrl { get; private set; }
        public bool IsActive { get; private set; } = true;

        protected Tenant()
        {
        }

        public Tenant(string name, string code, string logoUrl)
        {
            Name = name;
            Code = code;
            LogoUrl = logoUrl;
            RaiseDomainEvent(new TenantDomainEvent(PublicId, Code, Name));
        }

        public void Update(string? name,string? code ,string? logo)
        {
           if(!string.IsNullOrEmpty(name)) 
                Name = name;

           if(!string.IsNullOrEmpty(code))
                Code = code;

           if(!string.IsNullOrEmpty(logo)) 
                LogoUrl = logo;
        }

        public void Disable() => IsActive = false;
        public void Enable() => IsActive = true;
    }
}
