using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Factory.v1;

public class PostgresFactory : IConnectionFactoryResolver
{
    private readonly Dictionary<string, IConnectionFactory> _factories = new();

    public void Register(string name, IConnectionFactory factory)
    {
        _factories[name] = factory;
    }

    public IConnectionFactory Resolve(string name)
    {
        return _factories.TryGetValue(name, out var factory) ? factory : null;
    }
}
