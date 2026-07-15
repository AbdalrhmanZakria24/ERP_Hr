
public sealed record LoginCommand(
    string EmailOrUserName,
    string password,
    bool RemmberMe = true) : IRequest<ResultT<LoginResponse>>;