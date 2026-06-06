namespace SecureLoginHub.Domain.Helpers.v1;

public static class DateTimeHelper
{
    public static DateTime UtcNow() => DateTime.UtcNow;
    public static long ToUnixTimestamp(DateTime dateTime) => ((DateTimeOffset)dateTime).ToUnixTimeSeconds();
    public static DateTime FromUnixTimestamp(long timestamp) => DateTimeOffset.FromUnixTimeSeconds(timestamp).UtcDateTime;
}
