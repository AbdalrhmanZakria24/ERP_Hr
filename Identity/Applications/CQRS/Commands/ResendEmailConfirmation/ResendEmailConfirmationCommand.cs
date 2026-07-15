public sealed record ResendEmailConfirmationCommand
    (string EmailOrUsername) : IRequest<Result>;