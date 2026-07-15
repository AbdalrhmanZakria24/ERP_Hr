public sealed record ResetPasswordCommand(
    string password,
    string confirmPassword,
    string token,
    string userId) : IRequest<Result>;