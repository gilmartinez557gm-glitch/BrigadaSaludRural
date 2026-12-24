using Brigada.Infrastructure.Persistence;
using Npgsql;

namespace Brigada.Tests.Persistence;

public class CadenaConexionPostgresTests
{
    [Fact]
    public void DesdeUrl_convierte_el_formato_de_Railway()
    {
        var cadena = CadenaConexionPostgres.DesdeUrl(
            "postgresql://usuario:cl%40ve@servidor.interno:6543/brigada");

        var builder = new NpgsqlConnectionStringBuilder(cadena);

        Assert.Equal("servidor.interno", builder.Host);
        Assert.Equal(6543, builder.Port);
        Assert.Equal("brigada", builder.Database);
        Assert.Equal("usuario", builder.Username);
        Assert.Equal("cl@ve", builder.Password);
    }

    [Fact]
    public void Resolver_prefiere_DATABASE_URL_y_si_no_usa_la_configurada()
    {
        Assert.Contains(
            "Host=h",
            CadenaConexionPostgres.Resolver("postgres://u:p@h:5432/d", "Host=otro"));

        Assert.Equal(
            "Host=otro",
            CadenaConexionPostgres.Resolver(null, "Host=otro"));

        Assert.Null(CadenaConexionPostgres.Resolver(" ", null));
    }

    [Fact]
    public void DesdeUrl_rechaza_otros_formatos()
    {
        Assert.Throws<InvalidOperationException>(
            () => CadenaConexionPostgres.DesdeUrl("Server=x;Database=y"));
    }
}
