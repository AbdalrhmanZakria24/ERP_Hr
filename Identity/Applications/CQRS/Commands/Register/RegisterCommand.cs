
public sealed record RegisterCommand(
    string code,
    string firstName ,
    string middleName,
    string lastName,
    string email,
    string userName,
    string password,
    string confirmPassword
    ) : IRequest<ResultT<string>>;