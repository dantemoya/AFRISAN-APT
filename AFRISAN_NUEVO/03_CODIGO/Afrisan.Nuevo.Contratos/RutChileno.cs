using System.ComponentModel.DataAnnotations;

namespace Afrisan.Nuevo.Contratos;

/// <summary>
/// RUT chileno con dígito verificador (módulo 11), DEF-08 (29/11/2026). Acepta el RUT con o sin puntos y con o sin
/// guion, y lo normaliza sin puntos, con guion y con la K en mayúscula: <c>76.123.456-0</c> queda <c>76123456-0</c>.
/// La API y la web usan la misma regla.
/// </summary>
public static class RutChileno
{
    /// <summary>El RUT normalizado, o <c>null</c> si no tiene el formato o su dígito verificador no corresponde.</summary>
    public static string? Normalizar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return null;
        var limpio = texto.Trim().Replace(".", "").Replace(" ", "").ToUpperInvariant();
        var guion = limpio.LastIndexOf('-');
        if (guion < 0 && limpio.Length >= 2) { limpio = limpio[..^1] + "-" + limpio[^1..]; guion = limpio.Length - 2; }
        if (guion < 1 || guion != limpio.Length - 2) return null;
        var cuerpo = limpio[..guion].TrimStart('0');
        var digito = limpio[^1];
        if (cuerpo.Length is < 1 or > 8 || !cuerpo.All(char.IsAsciiDigit)) return null;
        return Digito(cuerpo) == digito ? $"{cuerpo}-{digito}" : null;
    }

    public static bool EsValido(string? texto) => Normalizar(texto) is not null;

    /// <summary>Dígito verificador del cuerpo numérico del RUT: 0 a 9 o K.</summary>
    public static char Digito(string cuerpo)
    {
        int suma = 0, factor = 2;
        for (var i = cuerpo.Length - 1; i >= 0; i--)
        {
            suma += (cuerpo[i] - '0') * factor;
            factor = factor == 7 ? 2 : factor + 1;
        }
        var resto = 11 - suma % 11;
        return resto switch { 11 => '0', 10 => 'K', _ => (char)('0' + resto) };
    }
}

/// <summary>Valida un RUT chileno. Un valor vacío lo rechaza <see cref="RequiredAttribute"/>, no este atributo.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class RutChilenoAttribute : ValidationAttribute
{
    public RutChilenoAttribute() : base("Ingresa un RUT válido, con su dígito verificador (por ejemplo, 76.123.456-0).") { }

    public override bool IsValid(object? value) =>
        value is null || value is string texto && (string.IsNullOrWhiteSpace(texto) || RutChileno.EsValido(texto));
}
