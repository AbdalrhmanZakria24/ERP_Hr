using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Apis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ApiControllerBase
    {
        public AccountController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet("get-one/{id}")]
        public async Task<IActionResult> Getone([FromRoute] string id)
        {
            var getOne = new GetCurrentUserQuerie(id);
            var result = await _mediator.Send(getOne);

            return this.ToActionResult<GetUsersDTO>(result);
        }

        [HttpPost("register/{tenantId:Guid}")]
        public async Task<IActionResult> Register([FromBody] RegisterDto Dto, [FromRoute] Guid tenantId)
        {
            var register =
                new RegisterCommand(tenantId, Dto.firstName, Dto.middleName, Dto.lastName, Dto.email, Dto.userName, Dto.Password, Dto.confirmPassword);

            var result = await _mediator.Send(register);

            return this.ToActionResult<string>(result);
        }

        [HttpGet("confirm-email/{userId}/{token}")]
        public async Task<IActionResult> ConfirmEmail([FromRoute] string userId, [FromRoute] string token)
        {
            var confirm = new ConfirmEmailCommand(userId, token);

            var result = await _mediator.Send(confirm);

            return this.ToActionResult(result);
        }

        [HttpPost("resend-email-confirmation")]
        public async Task<IActionResult> ResendEmailConfirmation([FromBody] ResendEmailConfirmationCommand command)
        {
            var result = await _mediator.Send(command);

            return this.ToActionResult(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]LoginCommand loginCommand)
        {
            var result = await _mediator.Send(loginCommand);

            return this.ToActionResult<LoginResponse>(result);
        }

        [HttpPost("forget-password")]
        public async Task<IActionResult> ForgetPassword([FromBody]ForgetPasswordCommand forgetPassword)
        {
            var result = await _mediator.Send(forgetPassword);

            return this.ToActionResult(result);
        }

        [HttpPost("validate-otp/{userId}")]
        public async Task<IActionResult> ValidateOtp([FromBody] ValidateOtp otp,[FromRoute]string userId)
        {
            var validate = new ValidateOtpCommand(otp.Otp, userId);

            var result = await _mediator.Send(validate);

            return this.ToActionResult<ValidatOtpDto>(result);
        }

        [HttpPost("reset-password/{userId}")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPassword reset,[FromRoute]string userId, [FromQuery]string token)
        {
            var resetPassword = new ResetPasswordCommand(reset.Password, reset.ConfirmPassword, token, userId);

            var result = await _mediator.Send(resetPassword);

            return this.ToActionResult(result);
        }

        [HttpPost("logout/{userId}")]
        public async Task<IActionResult> Logout([FromRoute]string userId)
        {
            var log = new LogoutAllCommand(userId);

            var result = await _mediator.Send(log);

            return this.ToActionResult(result);
        }
    }
}
