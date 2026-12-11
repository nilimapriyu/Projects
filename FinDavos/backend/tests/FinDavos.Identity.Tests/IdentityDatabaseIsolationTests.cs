using FinDavos.Identity.Domain.Models;
using FinDavos.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinDavos.Identity.Tests;

public class IdentityDatabaseIsolationTests
{
    [Fact]
    public void IdentityAccessGrants_ReferenceOnlyIdentityOwnedEntities()
    {
        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseInMemoryDatabase($"IdentityIsolation_{Guid.NewGuid()}")
            .Options;
        using var dbContext = new IdentityDbContext(options);
        var grantEntity = dbContext.Model.FindEntityType(typeof(UserAccessGrant));

        Assert.NotNull(grantEntity);
        Assert.All(
            grantEntity!.GetForeignKeys(),
            foreignKey => Assert.True(
                foreignKey.PrincipalEntityType.ClrType == typeof(User)
                || foreignKey.PrincipalEntityType.ClrType == typeof(Role)));
    }
}
