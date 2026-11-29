using System.Security.Claims;
using Afrisan.Nuevo.Api.Persistencia;
using Afrisan.Nuevo.Contratos;

namespace Afrisan.Nuevo.Api.Graficos;

public static class GraficosEndpoints
{
    /// <summary>GET /api/v1/graficos: indicadores y series de los gráficos, solo para Administrador y Jefatura.</summary>
    public static void MapGraficos(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/v1/graficos")
            .RequireAuthorization(p => p.RequireRole(RolesGraficos.Consulta.Split(',')));
        grupo.AddEndpointFilter(async (contexto, siguiente) =>
        {
            contexto.HttpContext.Response.Headers.CacheControl = "no-store";
            contexto.HttpContext.Response.Headers.XContentTypeOptions = "nosniff";
            return await siguiente(contexto);
        });
        grupo.MapGet("", async (PgGraficos repo, ClaimsPrincipal usuario, DateOnly? desde, DateOnly? hasta,
            int? sucursalId, long? refrigeranteId, int? tecnicoId) =>
                await repo.Consultar(PgDatabase.Actor(usuario), desde, hasta, sucursalId, refrigeranteId, tecnicoId));
    }
}
