namespace SecureLoginHub.Domain.Exceptions.v1;

public class UnauthorizedBusinessException : DomainException
{
    public UnauthorizedBusinessException(string message) : base(message) { }
}
