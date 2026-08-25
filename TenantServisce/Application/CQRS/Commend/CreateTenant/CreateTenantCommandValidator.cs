using FluentValidation;

namespace TenantServisce.Application.CQRS.Commend.CreateTenant
{
    public class CreateTenantCommandValidator : AbstractValidator<CreateTenantCommend>
    {
        public CreateTenantCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Code)
                .NotEmpty()
                .MaximumLength(50);
                
            RuleFor(x => x.LogoUrl)
                .MaximumLength(3000);
        }
    }
}
