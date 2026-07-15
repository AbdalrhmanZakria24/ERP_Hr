namespace Employee.Application.DTO.Employee
{
    public class GetEmployeeDto
    {
        public string EmployeeCode { get;  set; } = string.Empty;
        public string FirstName { get;  set; } = string.Empty;
        public string MiddleName { get;  set; } = string.Empty;
        public string LastName { get;  set; } = string.Empty;
        public string Email { get;  set; } = string.Empty;
        public string PhoneNumber { get;  set; } = string.Empty;
        public string NationalId { get;  set; } = string.Empty;
        public DateOnly BirthDate { get;  set; }
        public Gender Gender { get;  set; }
        public DateOnly HireDate { get;  set; }
        public int DepartmentId { get;  set; } 
        public int PositionId { get;  set; } 
        public int BranchId { get;  set; } 
        public EmploymentType EmploymentType { get;  set; }
        public EmployeeStatus Status { get;  set; }
        public Guid TenantId { get;  set; }
        public bool IsDeleted { get;  set; }
    }
}
