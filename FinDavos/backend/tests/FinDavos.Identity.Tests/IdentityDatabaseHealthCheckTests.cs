using FinDavos.Identity.API.HealthChecks;
using FinDavos.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FinDavos.Identity.Tests;

public class IdentityDatabaseHealthCheckTests
{
    [Fact]
    public async Task CheckHealthAsync_ReturnsHealthyWhenDatabaseIsAvailable()
    {
        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseInMemoryDatabase($"IdentityHealthCheck_{Guid.NewGuid()}")
            .Options;
        await using var dbContext = new IdentityDbContext(options);
        var healthCheck = new IdentityDatabaseHealthCheck(dbContext);

        var result = await healthCheck.CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Healthy, result.Status);
    }
}
