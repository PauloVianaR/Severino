using Severino.Domain.Constants;

namespace Severino.Tests;

public class DomainSmokeTests
{
    [Fact]
    public void Roles_ShouldExposeExpectedConstants()
    {
        Assert.Equal("Client", Roles.Client);
        Assert.Equal("Provider", Roles.Provider);
        Assert.Equal("Admin", Roles.Admin);
    }
}