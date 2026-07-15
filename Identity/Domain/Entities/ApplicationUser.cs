using Microsoft.AspNetCore.Identity;

namespace Identity.Domain.Entities
{
    public class ApplicationUser :IdentityUser 
    {
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedOnUtc { get; private set; }
        public DateTimeOffset? ModifiedOnUtc { get; private set; }
        public DateTimeOffset? LastLoginOnUtc { get; private set; }
        public Guid TenantId { get; private set; }

        protected ApplicationUser()
        {
        }
        public ApplicationUser(string firstName ,string midName,string lastName ,string email,string userName ,Guid tenantId)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            UserName = userName;
            TenantId = tenantId;
            MiddleName = midName;
        }

        public void Disable() =>IsActive = false;
        public void Enable() =>IsActive = true;

    }
}
