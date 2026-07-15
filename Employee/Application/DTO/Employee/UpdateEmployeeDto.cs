namespace Employee.Application.DTO.Employee
{
    public class UpdateEmployeeDto
    {
       public string? FirstName { get; set; }
       public string? MiddleName { get; set; }
       public string? LastName { get; set; }
       public string? Email { get; set; }
       public string? PhoneNumber {  get; set; } 
       public string? NationalId { get; set; }
       public DateOnly? BirthDate { get; set; }
       public Gender? Gender {  get; set; } 
       public EmploymentType? EmploymentType { get; set; }
       public EmployeeStatus? EmployeeStatus { get; set; }
       public Guid? DepartmentId { get; set; }
       public Guid? PositionId { get; set; }
       public Guid? BranchId { get; set; }
    }
}
