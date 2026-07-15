using Microsoft.AspNetCore.Identity;

namespace Identity.Domain.Entities
{
    public class ApplicationRole :IdentityRole
    {
        public string? Description { get; set; }
        public Guid TenantId { get; set; }

        protected ApplicationRole()
        {  
        }

        public ApplicationRole(string name,Guid tenantId, string? description = null)
        {
            Name = name; 
            Description = description;
            TenantId = tenantId;
        }
    }
}
