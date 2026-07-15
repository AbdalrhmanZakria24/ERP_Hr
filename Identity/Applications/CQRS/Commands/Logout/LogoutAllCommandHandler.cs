namespace Identity.Applications.CQRS.Commands.Logout
{
    public class LogoutAllCommandHandler : IRequestHandler<LogoutAllCommand, Result>
    {
        private readonly IUnitOfWork _unitOfWork;

        public LogoutAllCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Result> Handle(LogoutAllCommand request, CancellationToken cancellationToken)
        {
            var tokens = await _unitOfWork.RefreshTokenreposatory
                .GetAsync(x =>x.ApplicationUserId == request.UserId &&!x.IsRevoked);

            foreach (var token in tokens)
                token.Disable();

            await _unitOfWork.CommaitAsync();

            return Result.Success();
        }
    }
}
