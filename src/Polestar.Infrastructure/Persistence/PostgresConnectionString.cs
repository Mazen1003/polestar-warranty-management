using System.Data.Common;

namespace Polestar.Infrastructure.Persistence;

public static class PostgresConnectionString
{
    /// <summary>
    /// Render anger databasen som en adress (postgresql://användare:lösenord@värd/databas), men Npgsql
    /// behöver nyckel-värde-format. Andra värden returneras oförändrade.
    /// </summary>
    public static string Normalize(string value)
    {
        if (!value.StartsWith("postgres://") && !value.StartsWith("postgresql://")) return value;

        var uri = new Uri(value);
        var credentials = uri.UserInfo.Split(':', 2);
        return new DbConnectionStringBuilder
        {
            ["Host"] = uri.Host,
            ["Port"] = uri.Port > 0 ? uri.Port : 5432,
            ["Database"] = uri.AbsolutePath.TrimStart('/'),
            ["Username"] = Uri.UnescapeDataString(credentials[0]),
            ["Password"] = Uri.UnescapeDataString(credentials[1])
        }.ConnectionString;
    }
}
