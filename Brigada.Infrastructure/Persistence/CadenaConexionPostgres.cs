using Npgsql;

namespace Brigada.Infrastructure.Persistence;

/// <summary>
/// Obtiene la cadena de conexión de PostgreSQL.
/// En Railway la base llega en la variable DATABASE_URL con formato
/// postgresql://usuario:clave@host:puerto/base. En local se puede seguir
/// usando ConnectionStrings:DefaultConnection con formato Npgsql.
/// </summary>
public static class CadenaConexionPostgres
{
    public static string? Resolver(string? databaseUrl, string? cadenaConfigurada)
    {
        if (!string.IsNullOrWhiteSpace(databaseUrl))
        {
            return DesdeUrl(databaseUrl);
        }

        return string.IsNullOrWhiteSpace(cadenaConfigurada)
            ? null
            : cadenaConfigurada;
    }

    public static string DesdeUrl(string databaseUrl)
    {
        if (!Uri.TryCreate(databaseUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
        {
            throw new InvalidOperationException(
                "DATABASE_URL no tiene el formato postgresql://usuario:clave@host:puerto/base.");
        }

        var credenciales = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(credenciales[0]),
            Password = credenciales.Length > 1
                ? Uri.UnescapeDataString(credenciales[1])
                : null
        };

        return builder.ConnectionString;
    }
}
