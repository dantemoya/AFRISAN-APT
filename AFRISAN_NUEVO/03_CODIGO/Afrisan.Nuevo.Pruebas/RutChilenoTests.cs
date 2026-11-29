using System.ComponentModel.DataAnnotations;
using Afrisan.Nuevo.Contratos;

namespace Afrisan.Nuevo.Pruebas;

/// <summary>DEF-08 (29/11/2026): el RUT del cliente se valida con su dígito verificador y se guarda normalizado.</summary>
public sealed class RutChilenoTests
{
    [Theory]
    [InlineData("76.123.456-0", "76123456-0")]
    [InlineData("76123456-0", "76123456-0")]
    [InlineData("761234560", "76123456-0")]
    [InlineData(" 12.345.678-5 ", "12345678-5")]
    [InlineData("10.000.013-k", "10000013-K")]
    [InlineData("1000005-K", "1000005-K")]
    [InlineData("076123456-0", "76123456-0")]
    public void Acepta_y_normaliza_RUT_validos(string texto, string normalizado) =>
        Assert.Equal(normalizado, RutChileno.Normalizar(texto));

    [Theory]
    [InlineData("PRUEBA-1411")]
    [InlineData("76.123.456-1")]
    [InlineData("10000013-0")]
    [InlineData("123456789-0")]
    [InlineData("12-345678-5")]
    [InlineData("-5")]
    [InlineData("K-0")]
    [InlineData("")]
    [InlineData(null)]
    public void Rechaza_RUT_sin_formato_o_con_digito_incorrecto(string? texto) =>
        Assert.Null(RutChileno.Normalizar(texto));

    [Fact]
    public void Las_solicitudes_de_cliente_rechazan_un_RUT_invalido()
    {
        static bool Valida(object solicitud) => Validator.TryValidateObject(solicitud, new ValidationContext(solicitud), [], true);
        Assert.False(Valida(new CrearClienteRequest { Rut = "PRUEBA-1411", Nombre = "Cliente" }));
        Assert.False(Valida(new EditarClienteRequest { Rut = "76123456-1", Nombre = "Cliente", Version = 1 }));
        Assert.True(Valida(new CrearClienteRequest { Rut = "76.123.456-0", Nombre = "Cliente" }));
        Assert.True(Valida(new EditarClienteRequest { Rut = "10000013-K", Nombre = "Cliente", Version = 1 }));
    }
}
