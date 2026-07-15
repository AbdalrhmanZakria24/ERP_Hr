namespace Employee.Domain.Entities
{
    public class Department :AuditableEntity
    {
        public string DepartmentCode { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public Guid TenantId { get; private set; }
        public bool IsActive { get; private set; } = true;

        public ICollection<Employee> Employees { get; private set; } = new List<Employee>();

        protected Department()
        {
        }
            
        public Department(string name, string? description, Guid tenantId)
        {
            Name = name;
            Description = description;
            TenantId = tenantId;
            DepartmentCode = $"DEP-{Guid.NewGuid().ToString("N").Substring(0,8).ToUpper()}";
        }

        public void Update(string? name, string? description)
        {
            if (!string.IsNullOrWhiteSpace(name))
                Name = name;

            Description = description?.Trim();
        }

        public void GenrateCode(string  code) => DepartmentCode = code;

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
