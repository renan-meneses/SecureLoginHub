namespace SecureLoginHub.Domain.Exceptions.v1;

public class ConflictBusinessException : DomainException
{
    public ConflictBusinessException(string message) : base(message) { }
}
