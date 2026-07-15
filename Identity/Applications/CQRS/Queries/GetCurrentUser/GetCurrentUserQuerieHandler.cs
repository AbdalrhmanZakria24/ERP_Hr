using Azure.Core;
using Microsoft.AspNetCore.Identity;

namespace Identity.Applications.CQRS.Queries.GetCurrentUser
{
    public class GetCurrentUserQuerieHandler : IRequestHandler<GetCurrentUserQuerie, ResultT<GetUsersDTO>>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GetCurrentUserQuerieHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<ResultT<GetUsersDTO>> Handle(GetCurrentUserQuerie request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.userId);

            if (user is null)
                return ResultT<GetUsersDTO>.Failure(Error.NotFound);

            var role = await _userManager.GetRolesAsync(user);

            var result = new GetUsersDTO
            {
                Id = user.Id,
                TenantId = user.TenantId,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                UserName = user.UserName!,
                Email = user.Email!,
                Roles = role,
                EmailConfirmed = user.EmailConfirmed,
            };

            return ResultT<GetUsersDTO>.Success(result);
        }
    }
}
