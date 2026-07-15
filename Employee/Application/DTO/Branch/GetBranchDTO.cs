namespace Employee.Application.DTO.Branch
{
    public class GetBranchDTO
    {
        public string BranchCode { get;  set; } = string.Empty;
        public string Name { get;  set; } = string.Empty;
        public string? Description { get;  set; }
        public string Address { get;  set; } = string.Empty;
        public bool IsActive { get;  set; } 
    }
}
