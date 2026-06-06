using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SecureLoginHub.Domain.Aggregates;
using SecureLoginHub.Domain.Contracts.v1.Services;

namespace SecureLoginHub.Infra.Data.Postgres.Services.v1;

public class JwtTokenSettings
{
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public string Secret { get; set; }
    public int AccessTokenExpirationMinutes { get; set; } = 15;
}

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtTokenSettings _settings;

    public JwtTokenService(IOptions<JwtTokenSettings> settings)
    {
        _settings = settings.Value;
    }

    public string GenerateAccessToken(Access access)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, access.UserId.ToString()),
            new(ClaimTypes.Email, access.Email),
            new(ClaimTypes.Name, access.FullName)
        };

        claims.AddRange(access.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(access.Permissions.Select(perm => new Claim("permission", perm)));

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
