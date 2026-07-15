namespace Employee.Domain.Entities
{
    public class Branch :AuditableEntity
    {
        public string BranchCode { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public string Address { get; private set; } = string.Empty;
        public Guid TenantId { get; private set; }
        public bool IsActive { get; private set; } = true;

        public ICollection<Employee> Employees { get; private set; } = new List<Employee>();

        protected Branch()
        {
        }

        public Branch(string name, string? description, string address, Guid tenantId)
        {
            Name = name;
            Description = description;
            Address = address;
            TenantId = tenantId;
            BranchCode = $"Bran-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";

        }

        public void Update( string? name,string? description,string? address)
        {
            if (!string.IsNullOrWhiteSpace(name))
                Name = name.Trim();

            if (!string.IsNullOrWhiteSpace(description))
                Description = description.Trim();

            if (!string.IsNullOrWhiteSpace(address))
                Address = address.Trim();
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
