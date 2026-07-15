using Microsoft.AspNetCore.Identity;

namespace Identity.Applications.CQRS.Commands.Login
{
    public class LoginCommandHandlar : IRequestHandler<LoginCommand, ResultT<LoginResponse>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRefreshTokenGenerator _refreshToken;
        private readonly IUnitOfWork _unitOfWork;

        public LoginCommandHandlar(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtTokenService jwtTokenService,
            IRefreshTokenGenerator refreshToken,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
            _refreshToken = refreshToken;
            _unitOfWork = unitOfWork;
        }

        private ResultT<LoginResponse> EditError(string code,string des , ErrorType errorType)
        {
            var error = new Error(code, des,errorType);

            return ResultT<LoginResponse>.Failure(error);
        }

        public async Task<ResultT<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.EmailOrUserName) ??
                 await _userManager.FindByNameAsync(request.EmailOrUserName);

            if (user is null)
                return ResultT<LoginResponse>.Failure(Error.NotFound);

            if (!user.EmailConfirmed)
                return EditError("Identity.LoginError", "Email not confirm", ErrorType.Failure);
            

            var result = await _signInManager.PasswordSignInAsync(user, request.password, request.RemmberMe, true);

            if(result.IsLockedOut)
                return EditError("Identity.LoginError", "Account locked. Try again later", ErrorType.Failure);
            
            if(!result.Succeeded)
                return EditError("Identity.LoginError", "Invalid username or password", ErrorType.Failure);

            var accessToken = await _jwtTokenService.GenerateJwtTokenAsync(user);
            var refreshToken =  _refreshToken.GenerateRefreshToken();

            var refreshTokenEntity = new Domain.Entities.RefreshToken(user.Id, refreshToken,user.TenantId ,DateTime.UtcNow.AddDays(7));

            await _unitOfWork.RefreshTokenreposatory.CreateAsync(refreshTokenEntity, cancellationToken);

            await _unitOfWork.CommaitAsync();

            var FinalResponse = new LoginResponse
            {
                AdminId = user.Id,
                TenantId = user.TenantId,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RefreshTokenExpire = DateTime.UtcNow.AddDays(7)
            };

            return ResultT<LoginResponse>.Success(FinalResponse);
        }
    }
}
