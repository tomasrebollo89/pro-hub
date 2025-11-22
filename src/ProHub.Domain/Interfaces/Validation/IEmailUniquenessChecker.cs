namespace ProHub.Domain.Interfaces.Validation;

public interface IEmailUniquenessChecker
{
    Task<bool> IsEmailAlreadyInUse(string email, CancellationToken cancellationToken);
}