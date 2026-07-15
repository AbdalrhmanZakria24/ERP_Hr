
public sealed record ForgetPasswordCommand(string EmailOrUserName) : IRequest<Result>;