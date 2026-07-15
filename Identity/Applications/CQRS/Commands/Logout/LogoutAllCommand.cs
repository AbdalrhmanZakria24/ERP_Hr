public sealed record LogoutAllCommand(
    string UserId
) : IRequest<Result>;