namespace SecureLoginHub.Domain.Fixed.v1;

public class RepositoryResult<T>
{
    public bool Success { get; }
    public T Data { get; }
    public string ErrorMessage { get; }

    private RepositoryResult(bool success, T data, string errorMessage)
    {
        Success = success;
        Data = data;
        ErrorMessage = errorMessage;
    }

    public static RepositoryResult<T> Ok(T data) => new(true, data, null);
    public static RepositoryResult<T> Fail(string errorMessage) => new(false, default, errorMessage);
}
