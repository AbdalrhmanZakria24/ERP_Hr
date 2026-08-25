using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Identity.Applications.CQRS.Commands.Register
{
    public class RegisterCommandHandlar : IRequestHandler<RegisterCommand, ResultT<string>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ClientAppOptions _clientApp;
        private readonly ISendEmail _sendEmail;
        private readonly ILogger<RegisterCommandHandlar> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterCommandHandlar(
            UserManager<ApplicationUser> userManager,
            IOptions<ClientAppOptions> clientApp,
            ISendEmail sendEmail,
            ILogger<RegisterCommandHandlar> logger,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _clientApp = clientApp.Value;
            _sendEmail = sendEmail;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public async Task<ResultT<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var checkEmail = await _userManager.FindByEmailAsync(request.email) ??
                await _userManager.FindByNameAsync(request.userName);

            if (checkEmail is not null)
                return ResultT<string>.Failure(Error.AlreadyExist);

            var tenant = await _unitOfWork.TenantReferenceReposatory
                .GetOneAsync(x => x.Code == request.code);

            if(tenant is  null)
                return ResultT<string>.Failure(new Error("Register.notFoundTenant",
                    "Tenant not found",ErrorType.NotFound));

            var user = new ApplicationUser
                (request.firstName,
                request.middleName,
                request.lastName,
                request.email,
                request.userName,
                tenant.PublicTenantId);
            

            var result = await _userManager.CreateAsync(user, request.password);

            if (!result.Succeeded)
            {
                var errors = HandleError("Error.CreateUser", result, ErrorType.Failure);
                return ResultT<string>.Failure(errors);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, Roles.Admin);

            if(!roleResult.Succeeded)
            {
                var errors = HandleError("Error.roleResult", roleResult, ErrorType.Failure);
                return ResultT<string>.Failure(errors);
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);

            var confirmationLink =
                 $"{_clientApp.BaseUrl}/api/Account/Account/confirm-email/{user.Id}/{encodedToken}";

            try
            {
                var html = EmailTemplateBuilder.ConfirmEmail(user.FirstName,confirmationLink);

                await _sendEmail.SendEmailAsync(user.Email!, "Confirm email", html);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex,"Failed to send confirmation email.");
            }          

            return ResultT<string>.Success(user.Id);
        }

        private Error HandleError(string Description, IdentityResult result, ErrorType ErrorType)
        {
            var errorMessage = string.Join(",", result.Errors.Select(c => c.Description));
            var errors =
                new Error(Description, errorMessage, ErrorType);

            return errors;
        }
    }
}
