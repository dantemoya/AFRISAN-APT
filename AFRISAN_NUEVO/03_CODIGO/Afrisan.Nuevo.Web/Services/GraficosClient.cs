using System.Globalization;
using Afrisan.Nuevo.Contratos;

namespace Afrisan.Nuevo.Web.Services;

public sealed partial class InventarioClient
{
    /// <summary>Indicadores y series del módulo de gráficos (D-51). Sin fechas, la API usa los últimos 30 días.</summary>
    public Task<GraficosResponse> GraficosAsync(DateTime? desde, DateTime? hasta, int? sucursal, long? refrigerante, int? tecnico)
    {
        var query = new List<string>();
        void Agregar(string clave, string? valor) { if (valor is not null) query.Add(clave + "=" + Uri.EscapeDataString(valor)); }
        Agregar("desde", desde?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        Agregar("hasta", hasta?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        Agregar("sucursalId", sucursal?.ToString(CultureInfo.InvariantCulture));
        Agregar("refrigeranteId", refrigerante?.ToString(CultureInfo.InvariantCulture));
        Agregar("tecnicoId", tecnico?.ToString(CultureInfo.InvariantCulture));
        return ObtenerAsync<GraficosResponse>(query.Count == 0 ? "graficos" : "graficos?" + string.Join('&', query));
    }
}
