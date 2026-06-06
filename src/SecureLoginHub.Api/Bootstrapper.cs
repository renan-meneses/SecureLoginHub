using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Infra.Cache.Models.v1;
using SecureLoginHub.Infra.Cache.Services.v1;
using SecureLoginHub.Infra.Data.Postgres.Builder.v1;
using SecureLoginHub.Infra.Data.Postgres.Context.v1;
using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;
using SecureLoginHub.Infra.Data.Postgres.Factory.v1;
using SecureLoginHub.Infra.Data.Postgres.Repositories.v1;
using SecureLoginHub.Infra.Data.Postgres.Services.v1;
using System.Threading.RateLimiting;

namespace SecureLoginHub.Api;

public static class Bootstrapper
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwagger();
        services.AddJwtAuthentication(configuration);
        services.AddAuthorizationPolicies();
        services.AddCorsPolicy(configuration);
        services.AddPostgres(configuration);
        services.AddRepositories();
        services.AddServices();
        services.AddCache(configuration);
        services.AddMediatR();
        services.AddValidators();
        services.AddHealthChecks(configuration);
        services.AddRateLimiting(configuration);
        services.AddOpenTelemetry();
        services.AddHttpContextAccessor();

        return services;
    }

    private static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "SecureLoginHub API",
                Version = "v1",
                Description = "Production-ready Login API"
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    private static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("JwtToken");
        var secret = jwtSettings["Secret"];

        services.Configure<JwtTokenSettings>(jwtSettings);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                ClockSkew = TimeSpan.Zero
            };
        });

        return services;
    }

    private static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Domain.Resources.v1.SecurityPolicy.AdminOnly, policy => policy.RequireRole("admin"));
            options.AddPolicy(Domain.Resources.v1.SecurityPolicy.ManageUsers, policy => policy.RequireAssertion(ctx =>
                ctx.User.IsInRole("admin") || ctx.User.HasClaim("permission", "manage_users")));
            options.AddPolicy(Domain.Resources.v1.SecurityPolicy.ManageRoles, policy => policy.RequireAssertion(ctx =>
                ctx.User.IsInRole("admin") || ctx.User.HasClaim("permission", "manage_roles")));
            options.AddPolicy(Domain.Resources.v1.SecurityPolicy.ManagePermissions, policy => policy.RequireAssertion(ctx =>
                ctx.User.IsInRole("admin") || ctx.User.HasClaim("permission", "manage_permissions")));
            options.AddPolicy(Domain.Resources.v1.SecurityPolicy.ManageApiClients, policy => policy.RequireAssertion(ctx =>
                ctx.User.IsInRole("admin") || ctx.User.HasClaim("permission", "manage_api_clients")));
        });

        return services;
    }

    private static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? new[] { "http://localhost:3000" };

        services.AddCors(options =>
        {
            options.AddPolicy("AllowedOrigins", builder =>
            {
                builder.WithOrigins(origins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });

        return services;
    }

    private static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<SecureLoginHubDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(SecureLoginHubDbContext).Assembly.FullName);
                npgsql.EnableRetryOnFailure(3);
            }));

        var factory = new ConnectionFactory(connectionString);
        var postgresFactory = new PostgresFactory();
        postgresFactory.Register("default", factory);

        services.AddSingleton<IConnectionFactory>(factory);
        services.AddSingleton<IConnectionFactoryResolver>(postgresFactory);

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IApiClientRepository, ApiClientRepository>();

        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHashService, PasswordHashService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IAccessKeyHashService, AccessKeyHashService>();
        services.AddScoped<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }

    private static IServiceCollection AddCache(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.Configure<CacheOptions>(configuration.GetSection("CacheOptions"));
        services.AddSingleton<ICacheService, CacheServiceHandler>();

        return services;
    }

    private static IServiceCollection AddMediatR(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Domain.Commands.v1.RegisterUser.RegisterUserCommand).Assembly);
            cfg.RegisterServicesFromAssembly(typeof(Infra.Data.Queries.v1.GetUsers.GetUsersQuery).Assembly);
        });

        return services;
    }

    private static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssembly(typeof(Domain.Commands.v1.RegisterUser.RegisterUserCommandValidator).Assembly);

        return services;
    }

    private static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddHealthChecks()
            .AddNpgSql(connectionString, name: "postgres", tags: new[] { "db", "ready" });

        return services;
    }

    private static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var loginPerMinute = configuration.GetValue<int>("RateLimiting:LoginPerMinute", 5);
        var refreshPerMinute = configuration.GetValue<int>("RateLimiting:RefreshTokenPerMinute", 10);

        services.AddRateLimiter(options =>
        {
            options.AddPolicy("Login", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = loginPerMinute,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }));

            options.AddPolicy("RefreshToken", context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = refreshPerMinute,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }));

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });

        return services;
    }

    private static IServiceCollection AddOpenTelemetry(this IServiceCollection services)
    {
        services.AddOpenTelemetry();

        return services;
    }
}
