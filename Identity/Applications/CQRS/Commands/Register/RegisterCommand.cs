
public sealed record RegisterCommand(
    Guid tenantId,
    string firstName ,
    string middleName,
    string lastName,
    string email,
    string userName,
    string password,
    string confirmPassword
    ) : IRequest<ResultT<string>>;