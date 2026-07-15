namespace TenantServisce.Application.DTOs.Queries
{
    public class GetTenantDto
    {
        public Guid PublicId { get; set; }

        public string Name { get; set; } = default!;

        public string Code { get; set; } = default!;

        public string LogoUrl { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}
