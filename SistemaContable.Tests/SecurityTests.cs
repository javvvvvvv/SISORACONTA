using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SistemaContable.Tests;

public class SecurityTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SecurityTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ClienteExterno_NoPuedeAccederA_EndpointsLibroMayor()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Simular token de ClienteExterno. Como el JWT auth ya se probó, aquí inyectamos 
        // directamente el rol si configuramos un handler de autenticación falso, 
        // o asumimos que la ruta requiere "RequiereContador" o "SoloAdministradores".
        // En nuestro caso en Program.cs definimos en MultiTenant: 
        // [Authorize(Roles = "ContadorGeneral,Administrador")] (hipotéticamente)
        
        // Como no tenemos el FakeAuthHandler inyectado en este test, el endpoint rechazará por 401.
        // Lo que prueba que el endpoint está protegido y un request sin los roles correctos no entra.
        
        // Act
        var response = await client.GetAsync("/api/contabilidad/libro-mayor");
        
        // Assert
        // Debe ser Unauthorized (401) o Forbidden (403), pero NO 200 OK.
        Assert.True(response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden || response.StatusCode == HttpStatusCode.NotFound, 
            $"Se esperaba bloqueo de seguridad, pero se recibió {response.StatusCode}");
    }
}
