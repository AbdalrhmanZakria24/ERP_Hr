namespace Employee.Domain.Entities
{
    public class Employee : AuditableEntity
    {
        public string EmployeeCode { get; private set; } = string.Empty;
        public string FirstName { get; private set; } = string.Empty;
        public string MiddleName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PhoneNumber { get; private set; } = string.Empty;
        public string NationalId { get; private set; } = string.Empty;
        public DateOnly BirthDate {  get; private set; }
        public Gender Gender { get; private set; }
        public DateOnly HireDate { get; private set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public int DepartmentId { get; private set; } 
        public int PositionId { get; private set; } 
        public int BranchId { get; private set; } 
        public EmploymentType EmploymentType { get; private set; }
        public EmployeeStatus Status { get; private set; }= EmployeeStatus.Active;
        public Guid TenantId { get; private set; }
        public bool IsDeleted { get; private set; } = false;

        public Department Department { get; private set; } = default!;
        public Position Position { get; private set; } = default!;
        public Branch Branch { get; private set; } = default!;

        protected Employee()
        {
        }

        public Employee(string firstName, string middleName, string lastName, string email, string phoneNumber, string nationalId, DateOnly birthDate, Gender gender, int departmentId, int positionId, int branchId, EmploymentType employmentType, Guid tenantId)
        {
            FirstName = firstName;
            MiddleName = middleName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            NationalId = nationalId;
            BirthDate = birthDate;
            Gender = gender;
            DepartmentId = departmentId;
            PositionId = positionId;
            BranchId = branchId;
            EmploymentType = employmentType;
            TenantId = tenantId;
            EmployeeCode = $"EMP-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
            RaiseDomainEvent(new EmployeeCreatedDomainEvent(PublicId,TenantId,FirstName,LastName));

        }

        public void ChangeDepartment(int departmentId) => DepartmentId = departmentId;
        public void ChangePhone(string phone)=> PhoneNumber = phone;
        public void ChangeFirstname(string firstName)=> FirstName = firstName;
        public void ChangeMiddleName(string middleName)=> MiddleName = middleName;
        public void ChangeLastName(string lastName)=> LastName = lastName;
        public void ChangeNationalId(string nationalId) => NationalId = nationalId;
        public void ChangeBirthData(DateOnly birthData) => BirthDate = birthData;
        public void ChangeGender(Gender gender) => Gender = gender;
        public void ChangeEmploymentType(EmploymentType employmentType) => EmploymentType = employmentType;
        public void Suspend() => Status = EmployeeStatus.Suspended;
        public void Activate() => Status = EmployeeStatus.Active;
        public void Resign() => Status = EmployeeStatus.Resigned;
        public void Delete()=> IsDeleted = true;
        public void Restore() => IsDeleted = false;
        public void ChangePosition(int positionId)=> PositionId = positionId;
        public void ChangeBranch(int branchId)=> BranchId = branchId;
        public void ChangeEmail(string email)=> Email = email;

    }
}
