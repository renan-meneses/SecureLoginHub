namespace SecureLoginHub.Domain.Exceptions.v1;

public class ForbiddenBusinessException : DomainException
{
    public ForbiddenBusinessException(string message) : base(message) { }
}
