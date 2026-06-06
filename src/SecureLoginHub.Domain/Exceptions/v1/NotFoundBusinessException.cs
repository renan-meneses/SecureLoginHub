namespace SecureLoginHub.Domain.Exceptions.v1;

public class NotFoundBusinessException : DomainException
{
    public NotFoundBusinessException(string message) : base(message) { }
}
