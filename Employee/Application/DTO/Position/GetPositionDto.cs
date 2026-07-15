namespace Employee.Application.DTO.Position
{
    public class GetPositionDto
    {
        public string PositionCode { get;  set; } = string.Empty;
        public string Name { get;  set; } = string.Empty;
        public string? Description { get;  set; }
        public Guid TenantId { get;  set; }
        public bool IsActive { get;  set; }
    }
}
