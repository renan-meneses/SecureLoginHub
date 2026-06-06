namespace SecureLoginHub.Domain.Fixed.v1;

public class PossibleResponse<T>
{
    public bool HasValue { get; }
    public T Value { get; }
    public string ErrorMessage { get; }

    private PossibleResponse(bool hasValue, T value, string errorMessage)
    {
        HasValue = hasValue;
        Value = value;
        ErrorMessage = errorMessage;
    }

    public static PossibleResponse<T> Some(T value) => new(true, value, null);
    public static PossibleResponse<T> None(string errorMessage) => new(false, default, errorMessage);
}
