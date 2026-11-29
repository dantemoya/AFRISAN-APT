using System.Globalization;

namespace Afrisan.Nuevo.Contratos;

// Módulo de gráficos de AFRISAN (D-51). Reemplaza la integración con Power BI: la API agrega los
// registros en PostgreSQL y la web dibuja los gráficos con SVG propio, sin servicios externos.

public static class RolesGraficos
{
    public const string Consulta = "Administrador,Jefatura";
}

public sealed record GraficoGrupo(string Nombre, decimal Valor);
public sealed record GraficoOpcion(long Id, string Nombre);

/// <summary>Kg de un refrigerante en el período: solicitados y autorizados en OT no anuladas (por fecha de
/// creación) e instalados en operaciones confirmadas (por fecha de confirmación).</summary>
public sealed record GraficoRefrigerante(string Refrigerante, decimal KgSolicitados, decimal KgAutorizados, decimal KgInstalados);

/// <summary>Totales de un día del período, en hora de Chile. Los días sin registros no vienen.</summary>
public sealed record GraficoDia(DateOnly Dia, decimal KgInstalados, int OrdenesCreadas, int Incidencias, decimal CostoClp);

/// <summary>Consumo por sucursal (D-45): kg netos instalados, con la regla de los límites, y kg solicitados
/// en OT no anuladas, por semana (lunes a domingo) o mes, en hora de Chile. Periodo es "Semana" o "Mes".</summary>
public sealed record GraficoConsumo(string Periodo, DateOnly Inicio, int SucursalId, string Sucursal,
    int? ClienteId, string? Cliente, decimal KgInstalados, decimal KgSolicitados);

/// <summary>Indicadores del período. Una OT anulada no cuenta como abierta ni cerrada (D-44). El costo CLP
/// suma solo las valoraciones con conversión a CLP; las demás se cuentan en ValoracionesSinConversion.</summary>
public sealed record GraficosIndicadores(int Cilindros, int SinPesaje, int OrdenesAbiertas, int OrdenesCerradas,
    int OrdenesAnuladas, decimal KgInstalados, int RetiradosPendientes, int Incidencias, int IncidenciasAbiertas,
    decimal CostoClp, decimal KgValorados, int OperacionesValoradas, int ValoracionesSinConversion);

public sealed record GraficosResponse(DateTimeOffset GeneradoUtc, DateOnly Desde, DateOnly Hasta,
    GraficosIndicadores Indicadores,
    GraficoGrupo[] InventarioPorEstado, GraficoGrupo[] InventarioPorUbicacion, GraficoGrupo[] InventarioPorRefrigerante,
    GraficoGrupo[] OrdenesPorEstado, GraficoGrupo[] OrdenesPorSucursal, GraficoGrupo[] OrdenesPorTecnico,
    GraficoRefrigerante[] KgPorRefrigerante, GraficoGrupo[] CostoPorRefrigerante,
    GraficoDia[] PorDia, GraficoConsumo[] ConsumoPorSucursal,
    GraficoOpcion[] Sucursales, GraficoOpcion[] Refrigerantes, GraficoOpcion[] Tecnicos);

public enum Granularidad { Dia, Semana, Mes }

/// <summary>Un período de la serie de tiempo: Inicio y Fin ya recortados al rango consultado.</summary>
public sealed record GraficoPunto(DateOnly Inicio, DateOnly Fin, decimal Valor);

/// <summary>Cálculos de los gráficos que no dependen de la pantalla, para probarlos sin navegador.</summary>
public static class GraficosCalculo
{
    private static readonly CultureInfo Chile = CultureInfo.GetCultureInfo("es-CL");
    private static readonly string[] Meses = ["ene", "feb", "mar", "abr", "may", "jun", "jul", "ago", "sep", "oct", "nov", "dic"];

    /// <summary>Hasta 31 días se agrupa por día; hasta 26 semanas, por semana; si no, por mes.</summary>
    public static Granularidad Elegir(DateOnly desde, DateOnly hasta)
    {
        var dias = hasta.DayNumber - desde.DayNumber + 1;
        return dias <= 31 ? Granularidad.Dia : dias <= 182 ? Granularidad.Semana : Granularidad.Mes;
    }

    /// <summary>Lunes de la semana del día (las semanas van de lunes a domingo, como en D-45).</summary>
    public static DateOnly InicioSemana(DateOnly dia) => dia.AddDays(-(((int)dia.DayOfWeek + 6) % 7));

    public static DateOnly InicioMes(DateOnly dia) => new(dia.Year, dia.Month, 1);

    private static DateOnly Inicio(DateOnly dia, Granularidad g) =>
        g switch { Granularidad.Dia => dia, Granularidad.Semana => InicioSemana(dia), _ => InicioMes(dia) };

    private static DateOnly Siguiente(DateOnly inicio, Granularidad g) =>
        g switch { Granularidad.Dia => inicio.AddDays(1), Granularidad.Semana => inicio.AddDays(7), _ => inicio.AddMonths(1) };

    /// <summary>Agrupa los totales diarios en períodos seguidos que cubren todo el rango, con cero donde no hubo
    /// registros. El primer y el último período se recortan al rango: una semana o un mes incompleto se informa
    /// solo con sus días dentro del rango.</summary>
    public static GraficoPunto[] Serie(IEnumerable<GraficoDia> dias, DateOnly desde, DateOnly hasta,
        Granularidad granularidad, Func<GraficoDia, decimal> valor)
    {
        if (hasta < desde) throw new ArgumentException("La fecha final no puede ser anterior a la inicial.", nameof(hasta));
        var sumas = dias.Where(d => d.Dia >= desde && d.Dia <= hasta)
            .GroupBy(d => Inicio(d.Dia, granularidad))
            .ToDictionary(g => g.Key, g => g.Sum(valor));
        var puntos = new List<GraficoPunto>();
        for (var inicio = Inicio(desde, granularidad); inicio <= hasta; inicio = Siguiente(inicio, granularidad))
        {
            var fin = Siguiente(inicio, granularidad).AddDays(-1);
            puntos.Add(new(inicio < desde ? desde : inicio, fin > hasta ? hasta : fin, sumas.GetValueOrDefault(inicio)));
        }
        return [.. puntos];
    }

    /// <summary>Marcas del eje con números redondos (1, 2, 2,5 o 5 por una potencia de 10), desde 0 hasta
    /// cubrir el máximo. Con <paramref name="enteros"/> el paso nunca es fraccionario (conteos de OT o incidencias).</summary>
    public static decimal[] Marcas(decimal maximo, bool enteros = false, int intervalos = 4)
    {
        if (maximo <= 0) return [0m, 1m];
        var bruto = maximo / intervalos;
        var potencia = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)bruto)));
        var paso = new[] { 1m, 2m, 2.5m, 5m, 10m }.Select(f => f * potencia)
            .Where(p => !enteros || p == decimal.Truncate(p))
            .FirstOrDefault(p => p >= bruto);
        if (paso <= 0) paso = enteros ? Math.Max(1m, decimal.Ceiling(bruto)) : bruto;
        var cantidad = (int)decimal.Ceiling(maximo / paso);
        return [.. Enumerable.Range(0, cantidad + 1).Select(i => i * paso)];
    }

    /// <summary>Largo de una barra como porcentaje del máximo, para el atributo width de SVG. Un valor positivo
    /// muy pequeño conserva un mínimo visible.</summary>
    public static string Porcentaje(decimal valor, decimal maximo)
    {
        var p = valor <= 0 || maximo <= 0 ? 0m : Math.Max(0.5m, Math.Round(valor * 100m / maximo, 2));
        return Math.Min(p, 100m).ToString(CultureInfo.InvariantCulture) + "%";
    }

    public static string Numero(decimal valor, int decimales) => valor.ToString("N" + decimales, Chile);

    /// <summary>Texto corto para el eje: completo bajo 10.000, «12,5 mil» y «1,2 M» desde ahí.</summary>
    public static string Compacto(decimal valor)
    {
        var abs = Math.Abs(valor);
        if (abs >= 1_000_000m) return (valor / 1_000_000m).ToString("0.#", Chile) + " M";
        if (abs >= 10_000m) return (valor / 1_000m).ToString("0.#", Chile) + " mil";
        return valor.ToString("#,##0.##", Chile);
    }

    // Las barras van entre comillas: en un formato de fecha, «/» es el separador de la cultura, y en es-CL es «-».
    private static string Fecha(DateOnly dia) => dia.ToString("dd'/'MM'/'yyyy", Chile);
    private static string DiaMes(DateOnly dia) => dia.ToString("dd'/'MM", Chile);

    /// <summary>Nombre del período para tablas y lecturas: «lun. 03/11/2026», «03/11 al 09/11/2026» o
    /// «noviembre de 2026». Un período recortado al rango muestra sus días reales.</summary>
    public static string Periodo(GraficoPunto punto, Granularidad granularidad)
    {
        if (granularidad == Granularidad.Dia || punto.Inicio == punto.Fin)
            return punto.Inicio.ToString("ddd ", Chile) + Fecha(punto.Inicio);
        var mesCompleto = punto.Inicio.Day == 1 && punto.Fin == InicioMes(punto.Fin).AddMonths(1).AddDays(-1);
        return granularidad == Granularidad.Mes && mesCompleto
            ? punto.Inicio.ToString("MMMM 'de' yyyy", Chile)
            : $"{DiaMes(punto.Inicio)} al {Fecha(punto.Fin)}";
    }

    /// <summary>Rótulo corto bajo cada columna: «03/11» para días y semanas, «nov 2026» para meses.</summary>
    public static string Rotulo(GraficoPunto punto, Granularidad granularidad) => granularidad == Granularidad.Mes
        ? $"{Meses[punto.Inicio.Month - 1]} {punto.Inicio.Year}"
        : DiaMes(punto.Inicio);
}
