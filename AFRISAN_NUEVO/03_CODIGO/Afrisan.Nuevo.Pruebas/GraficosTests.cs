using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Claims;
using Afrisan.Nuevo.Api;
using Afrisan.Nuevo.Contratos;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Afrisan.Nuevo.Pruebas;

// D-51: módulo de gráficos propio, en reemplazo de Power BI. Cálculos de las series y del eje, sin navegador.
public sealed class GraficosTests
{
    private static GraficoDia Dia(int mes, int dia, decimal kg = 0, int ot = 0) => new(new(2026, mes, dia), kg, ot, 0, 0);

    [Theory]
    [InlineData(1, Granularidad.Dia)]
    [InlineData(31, Granularidad.Dia)]
    [InlineData(32, Granularidad.Semana)]
    [InlineData(182, Granularidad.Semana)]
    [InlineData(183, Granularidad.Mes)]
    public void La_agrupacion_sugerida_depende_del_largo_del_periodo(int dias, Granularidad esperada)
    {
        var desde = new DateOnly(2026, 1, 1);
        Assert.Equal(esperada, GraficosCalculo.Elegir(desde, desde.AddDays(dias - 1)));
    }

    [Fact]
    public void La_serie_diaria_cubre_todo_el_rango_con_ceros()
    {
        var serie = GraficosCalculo.Serie([Dia(11, 3, kg: 2.5m), Dia(11, 5, kg: 1m), Dia(11, 20, kg: 9m)],
            new(2026, 11, 2), new(2026, 11, 6), Granularidad.Dia, d => d.KgInstalados);

        Assert.Equal([0m, 2.5m, 0m, 1m, 0m], serie.Select(p => p.Valor)); // el 20/11 queda fuera del rango
        Assert.All(serie, p => Assert.Equal(p.Inicio, p.Fin));
    }

    [Fact]
    public void Las_semanas_van_de_lunes_a_domingo_y_se_recortan_al_rango()
    {
        // Del miércoles 28/10 al martes 10/11/2026: tres semanas, la primera y la última incompletas.
        var serie = GraficosCalculo.Serie([Dia(10, 28, ot: 1), Dia(11, 1, ot: 2), Dia(11, 2, ot: 4), Dia(11, 10, ot: 8)],
            new(2026, 10, 28), new(2026, 11, 10), Granularidad.Semana, d => d.OrdenesCreadas);

        Assert.Equal([
            new GraficoPunto(new(2026, 10, 28), new(2026, 11, 1), 3m),
            new GraficoPunto(new(2026, 11, 2), new(2026, 11, 8), 4m),
            new GraficoPunto(new(2026, 11, 9), new(2026, 11, 10), 8m)], serie);
        Assert.Equal(new DateOnly(2026, 10, 26), GraficosCalculo.InicioSemana(new(2026, 11, 1))); // domingo → lunes anterior
    }

    [Fact]
    public void Los_meses_cruzan_el_cambio_de_anio()
    {
        var serie = GraficosCalculo.Serie([Dia(12, 31, kg: 1m), new(new(2027, 1, 15), 2m, 0, 0, 0)],
            new(2026, 12, 15), new(2027, 2, 10), Granularidad.Mes, d => d.KgInstalados);

        Assert.Equal([new(2026, 12, 15), new(2027, 1, 1), new(2027, 2, 1)], serie.Select(p => p.Inicio));
        Assert.Equal([1m, 2m, 0m], serie.Select(p => p.Valor));
        Assert.Equal(new DateOnly(2027, 2, 10), serie[^1].Fin);
    }

    [Fact]
    public void Un_rango_invertido_no_arma_serie() =>
        Assert.Throws<ArgumentException>(() => GraficosCalculo.Serie([], new(2026, 11, 2), new(2026, 11, 1), Granularidad.Dia, d => d.KgInstalados));

    [Theory]
    [InlineData(7, false, new[] { 0, 2, 4, 6, 8 })]
    [InlineData(3, true, new[] { 0, 1, 2, 3 })]
    [InlineData(1, true, new[] { 0, 1 })]
    [InlineData(12345, false, new[] { 0, 5000, 10000, 15000 })]
    [InlineData(0, false, new[] { 0, 1 })]
    public void Las_marcas_del_eje_son_numeros_redondos(int maximo, bool enteros, int[] esperadas) =>
        Assert.Equal(esperadas.Select(x => (decimal)x), GraficosCalculo.Marcas(maximo, enteros));

    [Fact]
    public void Las_marcas_admiten_fracciones_si_no_son_conteos() =>
        Assert.Equal([0m, 0.1m, 0.2m, 0.3m], GraficosCalculo.Marcas(0.3m));

    [Theory]
    [InlineData(0, 10, "0%")]
    [InlineData(5, 10, "50%")]
    [InlineData(10, 10, "100%")]
    [InlineData(0.001, 10, "0.5%")] // un valor positivo nunca queda invisible
    [InlineData(-1, 10, "0%")]
    public void El_largo_de_la_barra_va_con_punto_decimal(double valor, double maximo, string esperado) =>
        Assert.Equal(esperado, GraficosCalculo.Porcentaje((decimal)valor, (decimal)maximo));

    [Theory]
    [InlineData(9999, "9.999")]
    [InlineData(12500, "12,5 mil")]
    [InlineData(1200000, "1,2 M")]
    [InlineData(2.5, "2,5")]
    public void El_eje_abrevia_desde_diez_mil(double valor, string esperado) =>
        Assert.Equal(esperado, GraficosCalculo.Compacto((decimal)valor));

    [Fact]
    public void Los_periodos_se_nombran_con_sus_dias_reales()
    {
        Assert.Equal("02/11 al 08/11/2026", GraficosCalculo.Periodo(new(new(2026, 11, 2), new(2026, 11, 8), 0), Granularidad.Semana));
        Assert.Equal("noviembre de 2026", GraficosCalculo.Periodo(new(new(2026, 11, 1), new(2026, 11, 30), 0), Granularidad.Mes));
        Assert.Equal("15/11 al 30/11/2026", GraficosCalculo.Periodo(new(new(2026, 11, 15), new(2026, 11, 30), 0), Granularidad.Mes));
        Assert.EndsWith("02/11/2026", GraficosCalculo.Periodo(new(new(2026, 11, 2), new(2026, 11, 2), 0), Granularidad.Dia));
        Assert.Equal("nov 2026", GraficosCalculo.Rotulo(new(new(2026, 11, 1), new(2026, 11, 30), 0), Granularidad.Mes));
        Assert.Equal("02/11", GraficosCalculo.Rotulo(new(new(2026, 11, 2), new(2026, 11, 8), 0), Granularidad.Semana));
    }

    [Fact]
    public void Solo_gestion_consulta_los_graficos() =>
        Assert.Equal(["Administrador", "Jefatura"], RolesGraficos.Consulta.Split(','));
}

// D-51 a través de HTTP, con la API real en modo memoria: Power BI ya no existe y sus tokens no sirven.
public sealed class GraficosApiTests(ApiMemoria api) : IClassFixture<ApiMemoria>
{
    [Theory]
    [InlineData("GET", "/api/v1/power-bi/tablas")]
    [InlineData("GET", "/api/v1/power-bi/tablas/inventario")]
    [InlineData("POST", "/api/v1/power-bi/token")]
    [InlineData("POST", "/api/v1/power-bi/proyecto-conectado")]
    [InlineData("GET", "/api/v1/power-bi/demo/configuracion")]
    [InlineData("GET", "/api/v1/power-bi/resumen")]
    public async Task Las_rutas_de_Power_BI_ya_no_existen(string metodo, string ruta)
    {
        var http = await api.Cliente("jefatura@afrisan.example");
        var respuesta = await http.SendAsync(new HttpRequestMessage(new HttpMethod(metodo), ruta));
        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    // El módulo usa PostgreSQL; en modo memoria la ruta no se publica, como Costos y Límites.
    [Fact]
    public async Task Los_graficos_no_se_publican_en_modo_memoria()
    {
        var http = await api.Cliente("jefatura@afrisan.example");
        Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync("/api/v1/graficos")).StatusCode);
    }

    // Un token de 30 días de la antigua conexión con Power BI (D-32) se rechaza aunque su firma y su
    // vigencia sean válidas: sin el middleware que lo limitaba, valdría como sesión completa.
    [Fact]
    public async Task Un_token_de_Power_BI_vigente_se_rechaza()
    {
        HttpClient Con(string token)
        {
            var http = api.CreateClient();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return http;
        }

        Assert.Equal(HttpStatusCode.Unauthorized, (await Con(Token(powerBi: true)).GetAsync("/api/v1/refrigerantes")).StatusCode);
        // Control: el mismo token sin el alcance de Power BI sí entra.
        Assert.Equal(HttpStatusCode.OK, (await Con(Token(powerBi: false)).GetAsync("/api/v1/refrigerantes")).StatusCode);
    }

    // Firma un token como lo hacía la API en modo memoria, con su clave del arranque actual.
    private string Token(bool powerBi)
    {
        var demo = api.Services.GetRequiredService<SesionesDemo>();
        var firma = (byte[])typeof(SesionesDemo).GetField("firma", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(demo)!;
        var cuenta = demo.Cuentas.Single(c => c.Rol == "Jefatura");
        List<Claim> claims = [new(ClaimTypes.NameIdentifier, cuenta.Email), new(ClaimTypes.Name, cuenta.Nombre), new(ClaimTypes.Role, cuenta.Rol)];
        if (powerBi) claims.Add(new("alcance", "powerbi"));
        var jwt = new JwtSecurityToken(SesionesDemo.Issuer, SesionesDemo.Audience, claims,
            notBefore: DateTime.UtcNow.AddMinutes(-1), expires: DateTime.UtcNow.AddDays(30),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(firma), SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
