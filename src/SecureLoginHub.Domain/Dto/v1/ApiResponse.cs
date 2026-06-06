namespace SecureLoginHub.Domain.Dto.v1;

public class ApiResponse<T>
{
    public bool Success { get; }
    public T Data { get; }
    public string Message { get; }

    public ApiResponse(bool success, T data, string message = null)
    {
        Success = success;
        Data = data;
        Message = message;
    }

    public static ApiResponse<T> Ok(T data) => new(true, data);
    public static ApiResponse<T> Ok(T data, string message) => new(true, data, message);
    public static ApiResponse<T> Fail(string message) => new(false, default, message);
}
