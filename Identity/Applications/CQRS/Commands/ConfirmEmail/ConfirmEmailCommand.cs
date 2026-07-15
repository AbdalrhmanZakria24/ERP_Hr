public sealed record ConfirmEmailCommand(
    string userId,
    string token) : IRequest<Result>;