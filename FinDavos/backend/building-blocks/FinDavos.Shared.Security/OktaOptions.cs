namespace FinDavos.Shared.Security;

/// <summary>
/// Configuration options for Okta OAuth 2.0 / OIDC JWT validation.
/// </summary>
public class OktaOptions
{
    public const string SectionName = "Okta";

    public string Authority { get; set; } = string.Empty;
    public string Audience { get; set; } = "api://default";
    public bool RequireHttpsMetadata { get; set; } = true;
}

public class DevJwtOptions
{
    public const string SectionName = "DevJwt";
    public const string DefaultDevKey = "FinDavos-Local-Dev-Signing-Key-32BytesMin!";

    public string SigningKey { get; set; } = DefaultDevKey;
    public string Issuer { get; set; } = "FinDavos.LocalDev";
    public string Audience { get; set; } = "api://default";
}
