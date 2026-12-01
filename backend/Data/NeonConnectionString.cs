using Npgsql;

namespace AutoLatino.Backend.Data;

public static class NeonConnectionString
{
    public static string Resolve(string connectionStringOrUrl)
    {
        if (!Uri.TryCreate(connectionStringOrUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
        {
            return connectionStringOrUrl;
        }

        var credentialsSeparator = uri.UserInfo.IndexOf(':');
        if (credentialsSeparator <= 0 || string.IsNullOrWhiteSpace(uri.AbsolutePath.Trim('/')))
        {
            throw new InvalidOperationException("DATABASE_URL must include a database name and credentials.");
        }

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Username = Uri.UnescapeDataString(uri.UserInfo[..credentialsSeparator]),
            Password = Uri.UnescapeDataString(uri.UserInfo[(credentialsSeparator + 1)..]),
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            SslMode = SslMode.Require
        };

        return builder.ConnectionString;
    }
}
