using Microsoft.AspNetCore.Identity;

namespace Identity.Applications.CQRS.Commands.ConfirmEmail
{
    public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, Result>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ConfirmEmailCommandHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.userId);

            if (user is null)
                return Result.Failure(Error.NotFound);

            if (user.EmailConfirmed)
                return Result.Success();

            var token = Uri.UnescapeDataString(request.token);

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
            {
                var errorMessage = string.Join(",", result.Errors.Select(c=>c.Description));

                var error = new Error("Identity.EmailConfirmation", errorMessage, ErrorType.Failure);

                return Result.Failure(error);
            }

            return Result.Success();

        }
    }
}
