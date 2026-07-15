namespace Employee.Application.DTO.Department
{
    public class GetDepartmentDto
    {
        public string DepartmentCode { get;  set; } = string.Empty;
        public string Name { get;  set; } = string.Empty;
        public string? Description { get;  set; }
        public bool IsActive { get;  set; } 
    }
}
