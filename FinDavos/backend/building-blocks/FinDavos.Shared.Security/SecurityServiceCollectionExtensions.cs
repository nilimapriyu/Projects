using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using FinDavos.Shared.Contracts.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace FinDavos.Shared.Security;

public static class SecurityServiceCollectionExtensions
{
    /// <summary>
    /// Registers Okta OIDC JWT Bearer authentication (or local DevJwt in Development when Okta is unconfigured),
    /// RBAC policies, and ICurrentUserService.
    /// </summary>
    public static IServiceCollection AddFinDavosSecurity(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var oktaSection = configuration.GetSection(OktaOptions.SectionName);
        services.Configure<OktaOptions>(oktaSection);

        var devJwtSection = configuration.GetSection(DevJwtOptions.SectionName);
        services.Configure<DevJwtOptions>(devJwtSection);

        var okta = oktaSection.Get<OktaOptions>() ?? new OktaOptions();
        var devJwt = devJwtSection.Get<DevJwtOptions>() ?? new DevJwtOptions();

        var hasOkta = !string.IsNullOrWhiteSpace(okta.Authority)
                      && !okta.Authority.Contains("${OKTA_ISSUER}", StringComparison.OrdinalIgnoreCase);

        if (!hasOkta && !environment.IsDevelopment())
        {
            throw new InvalidOperationException(
                "Okta:Authority must be configured outside the Development environment.");
        }

        if (!hasOkta &&
            (string.IsNullOrWhiteSpace(devJwt.SigningKey) ||
             Encoding.UTF8.GetByteCount(devJwt.SigningKey) < 32))
        {
            throw new InvalidOperationException(
                "DevJwt:SigningKey must be at least 32 bytes when using local development authentication.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                if (hasOkta)
                {
                    options.Authority = okta.Authority;
                    options.Audience = okta.Audience;
                    options.RequireHttpsMetadata = okta.RequireHttpsMetadata;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        NameClaimType = "name",
                        RoleClaimType = "groups"
                    };
                }
                else
                {
                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(devJwt.SigningKey));
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = key,
                        ValidateIssuer = true,
                        ValidIssuer = devJwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = devJwt.Audience,
                        ValidateLifetime = true,
                        NameClaimType = "name",
                        RoleClaimType = "groups"
                    };
                }
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(FinDavosPolicies.RequireAdmin, p =>
                p.RequireRole(FinDavosRoles.Admin, HealthcareRoles.PlatformAdmin))
            .AddPolicy(FinDavosPolicies.RequireAnalystOrAdmin, p =>
                p.RequireRole(FinDavosRoles.Admin, HealthcareRoles.PlatformAdmin, FinDavosRoles.Analyst))
            .AddPolicy(FinDavosPolicies.RequireAuthenticated, p => p.RequireAuthenticatedUser());

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
