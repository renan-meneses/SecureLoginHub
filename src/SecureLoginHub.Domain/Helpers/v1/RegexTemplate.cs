namespace SecureLoginHub.Domain.Helpers.v1;

public static class RegexTemplate
{
    public const string EmailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
    public const string PasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$";
    public const string NamePattern = @"^[a-zA-ZÀ-ÿ\s]{2,100}$";
}
