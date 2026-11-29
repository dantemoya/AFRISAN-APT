using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Afrisan.Nuevo.Contratos;
using Afrisan.Nuevo.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace Afrisan.Nuevo.Pruebas;

/// <summary>
/// DEF-17 (29/11/2026): al volver la red, la reconexión automática de la web (12/11) aplicaba por un instante una
/// sesión vacía, y la ruta protegida llevaba a /acceso a quien trabajaba sin conexión. SesionService se compila aquí
/// desde la web (enlace en el .csproj), con el almacenamiento del navegador y la red simulados.
/// </summary>
public sealed class ReconexionSesionTests
{
    private static readonly EntornoResponse Instalacion = new("instalacion-a", "PostgreSQL", "", []);

    [Fact]
    public async Task Al_reconectar_con_la_sesion_vigente_nunca_se_anuncia_una_sesion_vacia()
    {
        var (sesion, navegador, red) = Preparar(Instalacion);
        await sesion.InicializarAsync();
        Assert.True(sesion.SinConexion);
        Assert.True(sesion.Autenticado);

        var avisos = new List<Task<AuthenticationState>>();
        sesion.AuthenticationStateChanged += avisos.Add;
        red.Conectada = true;
        await sesion.InicializarAsync(); // lo que hace la reconexión en cuanto la API responde

        Assert.False(sesion.SinConexion);
        Assert.True(sesion.Autenticado);
        Assert.NotEmpty(avisos);
        foreach (var aviso in avisos) Assert.True((await aviso).User.Identity?.IsAuthenticated);
        Assert.True(navegador.Local.ContainsKey("afrisan_nuevo.sesion"));
    }

    [Fact]
    public async Task Al_reconectar_con_otra_instalacion_la_sesion_se_cierra()
    {
        var (sesion, navegador, red) = Preparar(Instalacion with { Instancia = "instalacion-b" });
        await sesion.InicializarAsync();
        Assert.True(sesion.Autenticado);

        red.Conectada = true;
        await sesion.InicializarAsync();

        Assert.False(sesion.Autenticado);
        Assert.False(navegador.Local.ContainsKey("afrisan_nuevo.sesion"));
    }

    // Sesión de técnico vigente guardada mientras estaba conectado a la instalación A; la API responde con «api».
    private static (SesionService Sesion, NavegadorSimulado Navegador, RedSimulada Red) Preparar(EntornoResponse api)
    {
        var navegador = new NavegadorSimulado();
        navegador.Local["afrisan_nuevo.sesion"] = JsonSerializer.Serialize(new SesionResponse("token-de-prueba",
            DateTimeOffset.UtcNow.AddHours(1), "Prueba Tecnico", "Tecnico", "tecnico@example.invalid"));
        navegador.Local["afrisan_nuevo.instancia"] = Instalacion.Instancia;
        navegador.Local["afrisan_nuevo.entorno"] = JsonSerializer.Serialize(Instalacion);
        var red = new RedSimulada(api);
        return (new SesionService(new HttpClient(red) { BaseAddress = new Uri("http://api.invalid/api/v1/") }, navegador), navegador, red);
    }

    /// <summary>localStorage y sessionStorage del navegador, en memoria.</summary>
    private sealed class NavegadorSimulado : IJSRuntime
    {
        public Dictionary<string, string> Local { get; } = [];
        private readonly Dictionary<string, string> sesionNavegador = [];

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            InvokeAsync<TValue>(identifier, CancellationToken.None, args);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            var almacen = identifier.StartsWith("localStorage.", StringComparison.Ordinal) ? Local : sesionNavegador;
            var clave = (string)args![0]!;
            object? valor = null;
            switch (identifier[(identifier.IndexOf('.') + 1)..])
            {
                case "getItem": valor = almacen.GetValueOrDefault(clave); break;
                case "setItem": almacen[clave] = (string)args[1]!; break;
                case "removeItem": almacen.Remove(clave); break;
                default: throw new NotSupportedException(identifier);
            }
            return ValueTask.FromResult((TValue)valor!);
        }
    }

    /// <summary>API que responde GET entorno, o que falla como si no hubiera red.</summary>
    private sealed class RedSimulada(EntornoResponse entorno) : HttpMessageHandler
    {
        public bool Conectada { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!Conectada) throw new HttpRequestException("Sin red (simulada).");
            Assert.EndsWith("/api/v1/entorno", request.RequestUri!.AbsolutePath);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(entorno) });
        }
    }
}
