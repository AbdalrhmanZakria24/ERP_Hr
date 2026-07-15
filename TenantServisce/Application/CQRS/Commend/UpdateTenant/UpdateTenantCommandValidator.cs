namespace TenantServisce.Application.CQRS.Commend.UpdateTenant
{
    public class UpdateTenantCommandValidator : AbstractValidator<UpdateTenantCommand>
    {
        public UpdateTenantCommandValidator()
        {
            RuleFor(c => c.tenantId)
                .NotEmpty();

            RuleFor(c => c.Name)
                .MaximumLength(100);

            RuleFor(c => c.Code)
                .MaximumLength(50);

            RuleFor(c => c.LogoUrl)
                .MaximumLength(500);
        }
    }
}
