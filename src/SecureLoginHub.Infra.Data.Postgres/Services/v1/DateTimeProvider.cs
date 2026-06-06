using SecureLoginHub.Domain.Contracts.v1.Services;

namespace SecureLoginHub.Infra.Data.Postgres.Services.v1;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow() => DateTime.UtcNow;
}
