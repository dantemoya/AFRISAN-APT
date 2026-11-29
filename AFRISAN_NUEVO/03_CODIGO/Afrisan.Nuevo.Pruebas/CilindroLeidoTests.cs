using Afrisan.Nuevo.Contratos;
using Afrisan.Nuevo.Web.Services;

namespace Afrisan.Nuevo.Pruebas;

/// <summary>
/// DEF-16 (Q6, 29/11/2026): «Identificar cilindro» entrega a la ficha el cilindro que ya leyó, para no pedirlo dos veces.
/// CilindroLeido se compila aquí desde la web (enlace en el .csproj).
/// </summary>
public sealed class CilindroLeidoTests
{
    private static readonly CilindroResponse Cilindro = new(1, "AF-00001", "SER-1", 1, "R-410A", "Refrigerante de prueba",
        10_000, 1_000, "Disponible", DateTimeOffset.UtcNow, null);

    [Fact]
    public void La_ficha_recibe_el_cilindro_leido_una_sola_vez()
    {
        var leido = new CilindroLeido();
        leido.Guardar(Cilindro);
        Assert.Same(Cilindro, leido.Tomar("af-00001"));
        Assert.Null(leido.Tomar("AF-00001"));
    }

    [Fact]
    public void Otro_codigo_o_una_lectura_antigua_obligan_a_consultar_la_API()
    {
        var ahora = DateTimeOffset.UtcNow;
        var leido = new CilindroLeido(() => ahora);
        leido.Guardar(Cilindro);
        Assert.Null(leido.Tomar("AF-00002"));
        Assert.Null(leido.Tomar("AF-00001"));

        leido.Guardar(Cilindro);
        ahora = ahora.AddSeconds(31);
        Assert.Null(leido.Tomar("AF-00001"));
    }
}
