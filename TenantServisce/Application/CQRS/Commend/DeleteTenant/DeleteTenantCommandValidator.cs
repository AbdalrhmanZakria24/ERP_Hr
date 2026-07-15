namespace TenantServisce.Application.CQRS.Commend.DeleteTenant
{
    public class DeleteTenantCommandValidator :AbstractValidator<DeleteTenantCommand>
    {
        public DeleteTenantCommandValidator()
        {
            RuleFor(c => c.TenantId)
                .NotEmpty();

        }
    }
}
