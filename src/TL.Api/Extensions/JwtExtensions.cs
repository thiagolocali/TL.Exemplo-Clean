using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace TL.Api.Extensions;

public static class JwtExtensions
{
    /// <summary>
    /// Configura autenticação JWT Bearer.
    ///
    /// Configuração necessária em appsettings.json (ou User Secrets em dev):
    /// "Jwt": {
    ///   "Key": "chave-secreta-minimo-32-caracteres",
    ///   "Issuer": "tl-api",
    ///   "Audience": "tl-clients",
    ///   "ExpiresInMinutes": 60
    /// }
    ///
    /// Em produção, a Key deve vir de variável de ambiente ou Azure Key Vault —
    /// nunca em texto claro no appsettings de produção.
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("Jwt");
        var key        = jwtSection["Key"]
            ?? throw new InvalidOperationException("Jwt:Key não configurada. Use User Secrets em desenvolvimento.");

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer           = true,
                    ValidateAudience         = true,
                    ValidateLifetime         = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer      = jwtSection["Issuer"]   ?? "tl-api",
                    ValidAudience    = jwtSection["Audience"]  ?? "tl-clients",
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

                    ClockSkew = TimeSpan.FromMinutes(1)
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = ctx =>
                    {
                        ctx.Response.Headers.Append("WWW-Authenticate", "Bearer error=\"invalid_token\"");
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }
}
