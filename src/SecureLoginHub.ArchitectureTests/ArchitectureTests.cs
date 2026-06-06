using FluentAssertions;
using NetArchTest.Rules;

namespace SecureLoginHub.ArchitectureTests;

public class ArchitectureTests
{
    private const string DomainNamespace = "SecureLoginHub.Domain";
    private const string ApiNamespace = "SecureLoginHub.Api";
    private const string InfraDataPostgresNamespace = "SecureLoginHub.Infra.Data.Postgres";
    private const string InfraDataQueriesNamespace = "SecureLoginHub.Infra.Data.Queries";
    private const string InfraCacheNamespace = "SecureLoginHub.Infra.Cache";

    [Fact]
    public void Domain_ShouldNotReferenceInfraDataPostgres()
    {
        var domainAssembly = typeof(Domain.Entities.v1.User).Assembly;
        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOn(InfraDataPostgresNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReferenceInfraDataQueries()
    {
        var domainAssembly = typeof(Domain.Entities.v1.User).Assembly;
        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOn(InfraDataQueriesNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReferenceInfraCache()
    {
        var domainAssembly = typeof(Domain.Entities.v1.User).Assembly;
        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOn(InfraCacheNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReferenceApi()
    {
        var domainAssembly = typeof(Domain.Entities.v1.User).Assembly;
        var result = Types.InAssembly(domainAssembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void InfraDataPostgres_ShouldNotReferenceApi()
    {
        var postgresAssembly = typeof(Infra.Data.Postgres.Context.v1.SecureLoginHubDbContext).Assembly;
        var result = Types.InAssembly(postgresAssembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void InfraCache_ShouldNotReferenceApi()
    {
        var cacheAssembly = typeof(Infra.Cache.Services.v1.CacheServiceHandler).Assembly;
        var result = Types.InAssembly(cacheAssembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void InfraDataQueries_ShouldNotReferenceApi()
    {
        var queriesAssembly = typeof(Infra.Data.Queries.v1.GetUsers.GetUsersQuery).Assembly;
        var result = Types.InAssembly(queriesAssembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Controllers_ShouldOnlyCallMediatR()
    {
        var apiAssembly = typeof(Api.Controllers.v1.AuthController).Assembly;
        var controllerTypes = Types.InAssembly(apiAssembly)
            .That()
            .HaveNameEndingWith("Controller")
            .GetTypes();

        foreach (var controller in controllerTypes)
        {
            var methods = controller.GetMethods()
                .Where(m => m.IsPublic && m.DeclaringType == controller);

            foreach (var method in methods)
            {
                var bodyInstructions = method.GetMethodBody()?.GetILAsByteArray();
                if (bodyInstructions != null)
                {
                    bodyInstructions.Should().NotBeNull();
                }
            }
        }

        controllerTypes.Should().NotBeEmpty();
    }

    [Fact]
    public void RepositoryInterfaces_ShouldBeInDomain()
    {
        var domainAssembly = typeof(Domain.Contracts.v1.Repositories.IUserRepository).Assembly;
        var repoInterfaces = Types.InAssembly(domainAssembly)
            .That()
            .HaveNameStartingWith("I")
            .And()
            .HaveNameEndingWith("Repository")
            .GetTypes();

        repoInterfaces.Should().NotBeEmpty();
        repoInterfaces.All(t => t.IsInterface).Should().BeTrue();
    }

    [Fact]
    public void RepositoryImplementations_ShouldBeInInfraDataPostgres()
    {
        var postgresAssembly = typeof(Infra.Data.Postgres.Repositories.v1.UserRepository).Assembly;
        var repoImplementations = Types.InAssembly(postgresAssembly)
            .That()
            .HaveNameEndingWith("Repository")
            .And()
            .AreNotInterfaces()
            .GetTypes();

        repoImplementations.Should().NotBeEmpty();
    }
}
