namespace SecureLoginHub.Domain.Exceptions.v1;

public class BusinessRuleException : DomainException
{
    public BusinessRuleException(string message) : base(message) { }
}
