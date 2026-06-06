namespace SecureLoginHub.Domain.Helpers.v1;

public static class EnumerableHelper
{
    public static bool IsNullOrEmpty<T>(this IEnumerable<T> source) => source == null || !source.Any();
}
