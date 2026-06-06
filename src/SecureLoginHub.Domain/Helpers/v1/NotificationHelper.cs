namespace SecureLoginHub.Domain.Helpers.v1;

public static class NotificationHelper
{
    public static string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2) return email;
        var name = parts[0];
        var masked = name.Length > 2 ? $"{name[..2]}***" : "***";
        return $"{masked}@{parts[1]}";
    }
}
