using System.Data.Common;
using Polestar.Infrastructure.Persistence;
using Xunit;

namespace Polestar.UnitTests;

public sealed class PostgresConnectionStringTests
{
    [Theory]
    [InlineData("postgresql://user:p%40ss@db.example.com/polestar", "5432")]
    [InlineData("postgres://user:p%40ss@db.example.com:6543/polestar", "6543")]
    public void Normalize_ConvertsUrl(string url, string expectedPort)
    {
        var result = new DbConnectionStringBuilder { ConnectionString = PostgresConnectionString.Normalize(url) };
        Assert.Equal("db.example.com", result["Host"].ToString());
        Assert.Equal(expectedPort, result["Port"].ToString());
        Assert.Equal("polestar", result["Database"].ToString());
        Assert.Equal("user", result["Username"].ToString());
        Assert.Equal("p@ss", result["Password"].ToString());
    }

    [Fact]
    public void Normalize_KeepsKeyValueFormat() =>
        Assert.Equal("Host=localhost;Database=polestar", PostgresConnectionString.Normalize("Host=localhost;Database=polestar"));
}
