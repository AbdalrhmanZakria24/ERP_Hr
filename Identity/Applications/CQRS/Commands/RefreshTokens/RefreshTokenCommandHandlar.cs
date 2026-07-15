using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Identity.Applications.CQRS.Commands.RefreshTokens
{
    public class RefreshTokenCommandHandlar : IRequestHandler<RefreshTokenCommand, ResultT<LoginResponse>>
    {
        private readonly IRefreshTokenGenerator _refreshToken;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public RefreshTokenCommandHandlar(IRefreshTokenGenerator refreshToken,
            IJwtTokenService jwtTokenService,
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork)
        {
            _refreshToken = refreshToken;
            _jwtTokenService = jwtTokenService;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        private ResultT<LoginResponse> EditError(string code, string des, ErrorType errorType)
        {
            var error = new Error(code, des, errorType);

            return ResultT<LoginResponse>.Failure(error);
        }
        public async Task<ResultT<LoginResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            ClaimsPrincipal principal;

            try
            {
                principal = _refreshToken.GetPrincipalFromExpiredToken(request.AccessToken);
            }
            catch
            {
                return EditError(
                    "Identity.RefreshToken",
                    "Invalid access token",
                    ErrorType.Failure);
            }

            var userId = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if(userId is null)
                return EditError("Identity.RefreshToken","Can not found user id",ErrorType.NotFound);

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return EditError("Identity.RefreshToken", "Can not found user", ErrorType.NotFound);

            var refresh = await _unitOfWork.RefreshTokenreposatory
                .GetOneAsync(x => x.Token == request.RefreshToken && x.ApplicationUserId == user.Id);

            if (refresh is null)
                return EditError("Identity.RefreshToken","Can not found refresh token", ErrorType.NotFound);

            if(refresh.IsRevoked || refresh.ExpiresOnUtc <= DateTime.UtcNow)
                return EditError("Identity.RefreshToken", "Refresh token is not valid", ErrorType.Failure);

            refresh.Disable();

             _unitOfWork.RefreshTokenreposatory.Update(refresh);

            var accessToken = await _jwtTokenService.GenerateJwtTokenAsync(user);
            var refreshToken = _refreshToken.GenerateRefreshToken();

            var expires = DateTime.UtcNow.AddDays(7);

            var refreshTokenEntity = new Domain.Entities.RefreshToken(user.Id, refreshToken,user.TenantId, expires);

            await _unitOfWork.RefreshTokenreposatory.CreateAsync(refreshTokenEntity,cancellationToken);

            await _unitOfWork.CommaitAsync();

            var FinalResponse = new LoginResponse
            {
                AdminId = user.Id,
                TenantId = user.TenantId,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RefreshTokenExpire = expires
            };

            return ResultT<LoginResponse>.Success(FinalResponse);

        }
    }
}
