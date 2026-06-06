namespace SecureLoginHub.Domain.Dto.v1;

public class ErrorResponse
{
    public string Type { get; }
    public string Message { get; }
    public string Detail { get; }
    public IEnumerable<ValidationError> Errors { get; }

    public ErrorResponse(string type, string message, string detail = null, IEnumerable<ValidationError> errors = null)
    {
        Type = type;
        Message = message;
        Detail = detail;
        Errors = errors;
    }
}

public class ValidationError
{
    public string Field { get; }
    public string Message { get; }

    public ValidationError(string field, string message)
    {
        Field = field;
        Message = message;
    }
}
