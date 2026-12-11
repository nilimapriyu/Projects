using FinDavos.Shared.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace FinDavos.Identity.Tests;

public class SecurityConfigurationTests
{
    [Fact]
    public void AddFinDavosSecurity_RequiresOktaOutsideDevelopment()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection()
            .Build();
        var services = new ServiceCollection();
        var environment = new TestHostEnvironment { EnvironmentName = Environments.Production };

        var exception = Assert.Throws<InvalidOperationException>(
            () => services.AddFinDavosSecurity(configuration, environment));

        Assert.Contains("Okta:Authority", exception.Message);
    }

    [Fact]
    public void AddFinDavosSecurity_AllowsLocalJwtInDevelopment()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection()
            .Build();
        var services = new ServiceCollection();
        var environment = new TestHostEnvironment { EnvironmentName = Environments.Development };

        services.AddFinDavosSecurity(configuration, environment);

        Assert.NotEmpty(services);
    }

    [Fact]
    public void AddFinDavosSecurity_RejectsShortDevelopmentSigningKey()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DevJwt:SigningKey"] = "too-short"
            })
            .Build();
        var services = new ServiceCollection();
        var environment = new TestHostEnvironment { EnvironmentName = Environments.Development };

        var exception = Assert.Throws<InvalidOperationException>(
            () => services.AddFinDavosSecurity(configuration, environment));

        Assert.Contains("at least 32 bytes", exception.Message);
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "FinDavos.Identity.Tests";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
