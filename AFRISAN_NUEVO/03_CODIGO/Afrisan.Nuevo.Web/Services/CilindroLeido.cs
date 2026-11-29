using Afrisan.Nuevo.Contratos;

namespace Afrisan.Nuevo.Web.Services;

/// <summary>
/// DEF-16 (Q2, 29/11/2026): «Identificar cilindro» entrega a la ficha el cilindro que acaba de consultar, para que la
/// ficha lo muestre sin volver a pedirlo a la API. Se entrega una sola vez y solo si es reciente.
/// </summary>
public sealed class CilindroLeido(Func<DateTimeOffset>? reloj = null)
{
    private static readonly TimeSpan Vigencia = TimeSpan.FromSeconds(30);
    private readonly Func<DateTimeOffset> ahora = reloj ?? (() => DateTimeOffset.UtcNow);
    private CilindroResponse? cilindro;
    private DateTimeOffset momento;

    public void Guardar(CilindroResponse leido) { cilindro = leido; momento = ahora(); }

    /// <summary>El cilindro leído si corresponde al código y se leyó hace menos de 30 s; después se olvida.</summary>
    public CilindroResponse? Tomar(string codigo)
    {
        var leido = cilindro;
        cilindro = null;
        return leido is not null && string.Equals(leido.Codigo, codigo, StringComparison.OrdinalIgnoreCase) && ahora() - momento < Vigencia
            ? leido : null;
    }
}
