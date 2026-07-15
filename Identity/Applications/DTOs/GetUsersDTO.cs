namespace Identity.Applications.DTOs
{
    public class GetUsersDTO
    {
        public string Id { get; set; } = string.Empty;
        public Guid TenantId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; }
        public IList<string> Roles { get; set; }  = new List<string>();
    }
}
