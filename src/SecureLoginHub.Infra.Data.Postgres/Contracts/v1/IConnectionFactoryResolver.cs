namespace SecureLoginHub.Infra.Data.Postgres.Contracts.v1;

public interface IConnectionFactoryResolver
{
    IConnectionFactory Resolve(string name);
}
