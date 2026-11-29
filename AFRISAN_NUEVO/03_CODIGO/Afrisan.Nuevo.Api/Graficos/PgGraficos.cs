using System.Globalization;
using Afrisan.Nuevo.Api.Persistencia;
using Afrisan.Nuevo.Contratos;

namespace Afrisan.Nuevo.Api.Graficos;

/// <summary>Datos del módulo de gráficos (D-51). Todo se filtra y agrega en PostgreSQL, en una sola transacción
/// de solo lectura, con los permisos que ya tiene afrisan_api: no exporta filas ni amplía accesos.</summary>
public sealed class PgGraficos(PgDatabase database)
{
    private static readonly TimeZoneInfo Chile = TimeZoneInfo.FindSystemTimeZoneById("America/Santiago");

    // Filtros comunes a todos los gráficos. Los días se cuentan en hora de Chile; las marcas se guardan en UTC.
    // EXISTS conserva el grano de la OT aunque pida más de un gas. Los pesos usan PesajeVigente (rectificaciones).
    private const string Conjunto = """
        WITH filtro AS (SELECT @p0::date desde,@p1::date hasta,@p2::integer sucursal,
          @p3::bigint gas,@p4::integer tecnico),
        elegibles AS (SELECT o.* FROM afrisan."OrdenTrabajo" o CROSS JOIN filtro f
          WHERE (f.sucursal IS NULL OR o."Id_Sucursal"=f.sucursal)
            AND (f.tecnico IS NULL OR o."Id_Tecnico"=f.tecnico)),
        ordenes AS (SELECT o.*,(o."FechaCreacion" AT TIME ZONE 'America/Santiago')::date dia FROM elegibles o CROSS JOIN filtro f
          WHERE (o."FechaCreacion" AT TIME ZONE 'America/Santiago')::date BETWEEN f.desde AND f.hasta
            AND EXISTS(SELECT 1 FROM afrisan."DetalleOT" d WHERE d."Id_OrdenTrabajo"=o."Id_OrdenTrabajo"
              AND (f.gas IS NULL OR d."Id_Refrigerante"=f.gas))),
        inventario AS (SELECT c."Estado",c."Ubicacion",c."Id_UltimoPesaje",g."CodigoRefrigerante" gas
          FROM afrisan."Cilindros" c JOIN afrisan."Refrigerantes" g ON g."Id_Refrigerante"=c."Id_Refrigerante" CROSS JOIN filtro f
          WHERE (f.sucursal IS NULL OR c."Id_Sucursal"=f.sucursal)
            AND (f.gas IS NULL OR c."Id_Refrigerante"=f.gas)
            AND (f.tecnico IS NULL OR c."Id_Tecnico"=f.tecnico)),
        operaciones AS (SELECT op."Tipo",g."CodigoRefrigerante" gas,o."Id_Sucursal" sucursal,
            (op."FechaConfirmacion" AT TIME ZONE 'America/Santiago')::date dia,
            (p."PesoBrutoGr"-c."TaraGr")/1000.0 kilos,
            (op."Tipo"='Reemplazo' AND NOT EXISTS(SELECT 1 FROM afrisan."RecepcionBodega" r WHERE r."Id_Operacion"=op."Id_Operacion")) pendiente
          FROM afrisan."OperacionTerreno" op JOIN elegibles o USING("Id_OrdenTrabajo")
          JOIN afrisan."Cilindros" c ON c."Id_Cilindro"=op."Id_Instalado"
          JOIN afrisan."Refrigerantes" g ON g."Id_Refrigerante"=c."Id_Refrigerante"
          JOIN afrisan."PesajeVigente" p ON p."Id_Pesaje"=op."Id_PesajeInstalado" CROSS JOIN filtro f
          WHERE op."Estado"='Registrada'
            AND (op."FechaConfirmacion" AT TIME ZONE 'America/Santiago')::date BETWEEN f.desde AND f.hasta
            AND (f.gas IS NULL OR c."Id_Refrigerante"=f.gas)),
        incidencias AS (SELECT i."FechaRevision",(i."Fecha" AT TIME ZONE 'America/Santiago')::date dia
          FROM afrisan."Incidencia" i JOIN elegibles o USING("Id_OrdenTrabajo") CROSS JOIN filtro f
          WHERE (i."Fecha" AT TIME ZONE 'America/Santiago')::date BETWEEN f.desde AND f.hasta
            AND EXISTS(SELECT 1 FROM afrisan."DetalleOT" d WHERE d."Id_OrdenTrabajo"=o."Id_OrdenTrabajo"
              AND (f.gas IS NULL OR d."Id_Refrigerante"=f.gas))),
        costos AS (SELECT g."CodigoRefrigerante" gas,c."Cantidad" gramos,c."TotalClp" clp,c."Id_Operacion" operacion,
            (c."FechaValoracion" AT TIME ZONE 'America/Santiago')::date dia
          FROM afrisan."Costos" c JOIN afrisan."OperacionTerreno" op ON op."Id_Operacion"=c."Id_Operacion"
          JOIN elegibles o ON o."Id_OrdenTrabajo"=op."Id_OrdenTrabajo"
          JOIN afrisan."Cilindros" ci ON ci."Id_Cilindro"=op."Id_Instalado"
          JOIN afrisan."Refrigerantes" g ON g."Id_Refrigerante"=ci."Id_Refrigerante" CROSS JOIN filtro f
          WHERE c."Concepto"='Refrigerante' AND c."Unidad"='g'
            AND (c."FechaValoracion" AT TIME ZONE 'America/Santiago')::date BETWEEN f.desde AND f.hasta
            AND (f.gas IS NULL OR ci."Id_Refrigerante"=f.gas))
        """;

    public async Task<GraficosResponse> Consultar(int actor, DateOnly? desde, DateOnly? hasta,
        int? sucursalId, long? refrigeranteId, int? tecnicoId)
    {
        await using var u = await database.Open();
        await u.Exec("SET TRANSACTION ISOLATION LEVEL REPEATABLE READ, READ ONLY");
        await u.Query<string>("SELECT set_config('afrisan.id_usuario', @p0, true) AS \"Value\"", actor.ToString(CultureInfo.InvariantCulture));
        var generado = await u.One<DateTimeOffset>("SELECT transaction_timestamp() AS \"Value\"");
        // Sin fechas: los últimos 30 días hasta hoy en Chile, como la vista previa anterior.
        var fin = hasta ?? DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(generado, Chile).DateTime);
        var inicio = desde ?? fin.AddDays(-29);
        if (inicio > fin || sucursalId is <= 0 || refrigeranteId is <= 0 || tecnicoId is <= 0)
            throw new ReglaInventarioException("Revisa el rango de fechas y los filtros.");
        object?[] filtros = [inicio, fin, sucursalId, refrigeranteId, tecnicoId];
        Task<GraficoGrupo[]> Grupos(string sql) => u.Query<GraficoGrupo>(Conjunto + sql, filtros);

        var indicadores = await u.One<GraficosIndicadores>(Conjunto + """
            SELECT (SELECT count(*)::int FROM inventario) AS "Cilindros",
              (SELECT count(*)::int FROM inventario WHERE "Id_UltimoPesaje" IS NULL) AS "SinPesaje",
              (SELECT count(*)::int FROM ordenes WHERE "Estado" NOT IN ('Cerrada','Anulada')) AS "OrdenesAbiertas",
              (SELECT count(*)::int FROM ordenes WHERE "Estado"='Cerrada') AS "OrdenesCerradas",
              (SELECT count(*)::int FROM ordenes WHERE "Estado"='Anulada') AS "OrdenesAnuladas",
              (SELECT coalesce(sum(kilos),0) FROM operaciones) AS "KgInstalados",
              (SELECT count(*)::int FROM operaciones WHERE pendiente) AS "RetiradosPendientes",
              (SELECT count(*)::int FROM incidencias) AS "Incidencias",
              (SELECT count(*)::int FROM incidencias WHERE "FechaRevision" IS NULL) AS "IncidenciasAbiertas",
              (SELECT coalesce(sum(clp),0) FROM costos) AS "CostoClp",
              (SELECT coalesce(sum(gramos),0)/1000.0 FROM costos) AS "KgValorados",
              (SELECT count(DISTINCT operacion)::int FROM costos) AS "OperacionesValoradas",
              (SELECT count(*)::int FROM costos WHERE clp IS NULL) AS "ValoracionesSinConversion"
            """, filtros);

        // Inventario al corte: no usa el filtro de fechas.
        var porEstado = await Grupos("""SELECT "Estado" AS "Nombre",count(*)::numeric AS "Valor" FROM inventario GROUP BY 1 ORDER BY 2 DESC,1""");
        var porUbicacion = await Grupos("""SELECT "Ubicacion" AS "Nombre",count(*)::numeric AS "Valor" FROM inventario GROUP BY 1 ORDER BY 2 DESC,1""");
        var porGas = await Grupos("""SELECT gas AS "Nombre",count(*)::numeric AS "Valor" FROM inventario GROUP BY 1 ORDER BY 2 DESC,1""");

        // OT creadas en el período, en todos sus estados (las anuladas también, como en «OT por estado»).
        var ordenesPorEstado = await Grupos("""SELECT "Estado" AS "Nombre",count(*)::numeric AS "Valor" FROM ordenes GROUP BY 1 ORDER BY 2 DESC,1""");
        var ordenesPorSucursal = await Grupos("""
            SELECT s."NombreSucursal" AS "Nombre",count(*)::numeric AS "Valor"
            FROM ordenes o JOIN afrisan."Sucursales" s ON s."Id_Sucursal"=o."Id_Sucursal"
            GROUP BY s."Id_Sucursal",s."NombreSucursal" ORDER BY 2 DESC,1
            """);
        var ordenesPorTecnico = await Grupos("""
            SELECT t."Nombre"||' '||t."Apellido" AS "Nombre",count(*)::numeric AS "Valor"
            FROM ordenes o JOIN afrisan."Usuario" t ON t."Id_Usuario"=o."Id_Tecnico"
            GROUP BY t."Id_Usuario",t."Nombre",t."Apellido" ORDER BY 2 DESC,1
            """);

        var kgPorGas = await u.Query<GraficoRefrigerante>(Conjunto + """
            ,pedidos AS (SELECT g."CodigoRefrigerante" gas,d."GrSolicitados"/1000.0 sol,d."GrAutorizados"/1000.0 aut
              FROM ordenes o JOIN afrisan."DetalleOT" d ON d."Id_OrdenTrabajo"=o."Id_OrdenTrabajo"
              JOIN afrisan."Refrigerantes" g ON g."Id_Refrigerante"=d."Id_Refrigerante" CROSS JOIN filtro f
              WHERE o."Estado"<>'Anulada' AND (f.gas IS NULL OR d."Id_Refrigerante"=f.gas)),
            base AS (SELECT gas,sol,aut,0::numeric inst FROM pedidos
              UNION ALL SELECT gas,0::numeric,0::numeric,kilos FROM operaciones)
            SELECT gas AS "Refrigerante",sum(sol) AS "KgSolicitados",sum(aut) AS "KgAutorizados",sum(inst) AS "KgInstalados"
            FROM base GROUP BY 1 ORDER BY 1
            """, filtros);
        var costoPorGas = await Grupos("""SELECT gas AS "Nombre",sum(clp) AS "Valor" FROM costos WHERE clp IS NOT NULL GROUP BY 1 ORDER BY 2 DESC,1""");

        var porDia = await u.Query<GraficoDia>(Conjunto + """
            ,dias AS (SELECT dia,kilos kg,0 ot,0 inc,0::numeric clp FROM operaciones
              UNION ALL SELECT dia,0,1,0,0 FROM ordenes
              UNION ALL SELECT dia,0,0,1,0 FROM incidencias
              UNION ALL SELECT dia,0,0,0,coalesce(clp,0) FROM costos)
            SELECT dia AS "Dia",sum(kg) AS "KgInstalados",sum(ot)::int AS "OrdenesCreadas",
              sum(inc)::int AS "Incidencias",sum(clp) AS "CostoClp"
            FROM dias GROUP BY 1 ORDER BY 1
            """, filtros);

        // D-45: consumo por sucursal = kg instalados (regla de los límites) junto a los kg solicitados en OT no
        // anuladas, por semana (lunes a domingo) y por mes, con los mismos filtros de los indicadores.
        var consumo = await u.Query<GraficoConsumo>(Conjunto + """
            ,solicitados AS (SELECT o."Id_Sucursal" sucursal,o.dia,d."GrSolicitados"/1000.0 kilos
              FROM ordenes o JOIN afrisan."DetalleOT" d ON d."Id_OrdenTrabajo"=o."Id_OrdenTrabajo" CROSS JOIN filtro f
              WHERE o."Estado"<>'Anulada' AND (f.gas IS NULL OR d."Id_Refrigerante"=f.gas)),
            base AS (SELECT sucursal,dia,kilos inst,0::numeric sol FROM operaciones
              UNION ALL SELECT sucursal,dia,0::numeric,kilos FROM solicitados),
            periodos AS (SELECT 'Semana' periodo,date_trunc('week',dia::timestamp)::date inicio,sucursal,inst,sol FROM base
              UNION ALL SELECT 'Mes',date_trunc('month',dia::timestamp)::date,sucursal,inst,sol FROM base)
            SELECT p.periodo AS "Periodo",p.inicio AS "Inicio",s."Id_Sucursal" AS "SucursalId",s."NombreSucursal" AS "Sucursal",
              s."Id_Cliente" AS "ClienteId",cl."NombreEmpresa" AS "Cliente",sum(p.inst) AS "KgInstalados",sum(p.sol) AS "KgSolicitados"
            FROM periodos p JOIN afrisan."Sucursales" s ON s."Id_Sucursal"=p.sucursal
            JOIN afrisan."Cliente" cl ON cl."Id_Cliente"=s."Id_Cliente"
            GROUP BY 1,2,3,4,5,6 ORDER BY 1,2,6,4
            """, filtros);

        // Opciones de los filtros: solo valores que aparecen en registros.
        var sucursales = await u.Query<GraficoOpcion>("""
            SELECT DISTINCT s."Id_Sucursal"::bigint AS "Id",s."NombreSucursal" AS "Nombre"
            FROM afrisan."OrdenTrabajo" o JOIN afrisan."Sucursales" s USING("Id_Sucursal") ORDER BY 2
            """);
        var gases = await u.Query<GraficoOpcion>("""
            SELECT r."Id_Refrigerante" AS "Id",r."CodigoRefrigerante" AS "Nombre" FROM afrisan."Refrigerantes" r
            WHERE EXISTS(SELECT 1 FROM afrisan."DetalleOT" d WHERE d."Id_Refrigerante"=r."Id_Refrigerante")
              OR EXISTS(SELECT 1 FROM afrisan."Cilindros" c WHERE c."Id_Refrigerante"=r."Id_Refrigerante") ORDER BY 2
            """);
        var tecnicos = await u.Query<GraficoOpcion>("""
            SELECT DISTINCT t."Id_Usuario"::bigint AS "Id",t."Nombre"||' '||t."Apellido" AS "Nombre"
            FROM afrisan."OrdenTrabajo" o JOIN afrisan."Usuario" t ON t."Id_Usuario"=o."Id_Tecnico" ORDER BY 2
            """);

        return new(generado, inicio, fin, indicadores, porEstado, porUbicacion, porGas,
            ordenesPorEstado, ordenesPorSucursal, ordenesPorTecnico, kgPorGas, costoPorGas,
            porDia, consumo, sucursales, gases, tecnicos);
    }
}
