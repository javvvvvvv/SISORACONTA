using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Infrastructure.Interceptors;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SistemaContable.Application.Services;
using SistemaContable.Infrastructure.Services;
using SistemaContable.Api.Services;
using SistemaContable.Application.Reconciliation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<InmutabilidadPolizaInterceptor>();
builder.Services.AddScoped<SatCfdiParserService>();
builder.Services.AddScoped<ContabilizadorDinamicoService>();
builder.Services.AddScoped<EfosWatcherService>();
builder.Services.AddScoped<LectorExtractosBancariosService>();
builder.Services.AddScoped<MotorConciliacionService>();
builder.Services.AddScoped<CierreEjercicioService>();
builder.Services.AddScoped<NominaCfdiParserService>();
builder.Services.AddScoped<ContabilizadorNominaService>();
builder.Services.AddScoped<KardexValuacionService>();
builder.Services.AddScoped<AjusteAnualInflacionService>();
builder.Services.AddScoped<CufinCucaService>();
builder.Services.AddScoped<ConciliacionContableFiscalService>();
builder.Services.AddScoped<PracticeManagementService>();
builder.Services.AddScoped<CopilotoFinancieroService>();
builder.Services.AddScoped<TenantBackupService>();
builder.Services.AddScoped<TenantRestoreService>();
builder.Services.AddScoped<ColaboracionService>();
builder.Services.AddSignalR();
builder.Services.AddHostedService<SatAuditorWorkerService>();
builder.Services.AddScoped<SistemaContable.Infrastructure.Services.BalanzaSatXmlGeneratorService>();
builder.Services.AddScoped<SistemaContable.Api.Export.CleanExcelExporterService>();
builder.Services.AddScoped<SistemaContable.Api.Services.DeterminacionIvaService>();
builder.Services.AddScoped<SistemaContable.Api.Services.DiotExportService>();
builder.Services.AddSingleton<SistemaContable.Api.Services.InpcProviderService>();
builder.Services.AddScoped<SistemaContable.Api.Services.DepreciacionService>();
builder.Services.AddHttpClient<SistemaContable.Api.Services.BanxicoClientService>();
builder.Services.AddScoped<SistemaContable.Api.Services.RevaluacionCambiariaService>();
builder.Services.AddScoped<SistemaContable.Api.Services.AjusteAnualInflacionService>();
builder.Services.AddScoped<SistemaContable.Api.Services.ControlPresupuestalService>();
builder.Services.AddScoped<SistemaContable.Api.Services.ContabilidadElectronicaXmlService>();
builder.Services.AddScoped<SistemaContable.Api.Services.CertificadoSelloDigitalService>();
builder.Services.AddScoped<SistemaContable.Api.Services.SatXmlSignerService>();
builder.Services.AddScoped<SistemaContable.Api.Services.ITenantProvider, SistemaContable.Api.Services.TenantProvider>();
builder.Services.AddScoped<SistemaContable.Api.Services.CierreEjercicioService>();
builder.Services.AddSingleton<SistemaContable.Api.Services.TokenService>();

builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "SistemaContable",
            ValidAudience = "SistemaContableUsers",
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Falta configurar Jwt:Key")))
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSignalR();

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Falta configurar ConnectionString DefaultConnection")));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        if (exceptionHandlerPathFeature?.Error is DbUpdateConcurrencyException)
        {
            context.Response.StatusCode = 409;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { Error = "Otro usuario ha modificado este registro recientemente. Por favor, recargue para ver los cambios." });
        }
    });
});

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<SistemaContable.Api.Middlewares.IdempotencyMiddleware>();

app.MapHub<SistemaContable.Api.Hubs.ColaboracionHub>("/hubs/colaboracion");

// Colaboracion Endpoints
app.MapGet("/api/comentarios/{destinoTipo}/{destinoId:guid}", async (string destinoTipo, Guid destinoId, ColaboracionService service) =>
{
    return Results.Ok(await service.ObtenerComentariosAsync(destinoTipo, destinoId));
});

app.MapPost("/api/comentarios/{destinoTipo}/{destinoId:guid}", async (string destinoTipo, Guid destinoId, SistemaContable.Api.Services.ComentarioRequest req, ColaboracionService service, HttpContext ctx) =>
{
    var rfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";
    var res = await service.AgregarComentarioAsync(rfc, destinoTipo, destinoId, req.Contenido, req.AutorId);
    return Results.Ok(res);
});

app.MapPost("/api/comentarios/{id:guid}/resolver", async (Guid id, ColaboracionService service) =>
{
    await service.ResolverComentarioAsync(id);
    return Results.Ok();
});
app.UseMiddleware<SistemaContable.Api.Middlewares.TenantMiddleware>();

app.MapGet("/", () => "Sistema Contable API");



app.MapPost("/api/contabilizador/procesar-lote-xml", async (IFormFileCollection files, [FromServices] SatCfdiParserService parserService, [FromServices] ContabilizadorDinamicoService contabilizadorService, HttpContext ctx) =>
{
    var polizasPropuestas = new List<SistemaContable.Domain.Entities.Poliza>();
    var rfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";
    int folio = 1;

    foreach (var file in files)
    {
        using var stream = file.OpenReadStream();
        var cfdi = parserService.ParsearXml(stream);
        
        // Simular aplicación de ReglaContabilizacion
        var cuentaGastoId = Guid.Parse("50000000-0000-0000-0000-000000000001");
        var cuentaProveedorId = Guid.Parse("20000000-0000-0000-0000-000000000001");

        var poliza = contabilizadorService.GenerarProvisionCompraPpd(cfdi, cuentaGastoId, cuentaProveedorId, folio++);
        polizasPropuestas.Add(poliza);
    }
    return Results.Ok(polizasPropuestas);
}).DisableAntiforgery();

app.MapPost("/api/contabilizador/asentar-lote", async ([FromBody] List<SistemaContable.Domain.Entities.Poliza> polizas, [FromServices] AppDbContext dbContext, [FromServices] SistemaContable.Api.Services.TenantBackupService backupService, HttpContext ctx) =>
{
    var rfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";
    
    // Generar Snapshot automático previo
    await backupService.GenerarRespaldoAsync(rfc);

    using var transaction = await dbContext.Database.BeginTransactionAsync();
    try
    {
        foreach (var p in polizas)
        {
            p.EntidadRfc = rfc;
            dbContext.Polizas.Add(p);
        }
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
        return Results.Ok(new { Mensaje = $"Se asentaron {polizas.Count} pólizas en firme." });
    }
    catch (Exception ex)
    {
        await transaction.RollbackAsync();
        return Results.BadRequest($"Error al asentar lote: {ex.Message}");
    }
});

app.MapPost("/api/mantenimiento/respaldos/generar", async ([FromHeader(Name = "X-Tenant-RFC")] string? tenantRfc, [FromServices] TenantBackupService backupService) =>
{
    if (string.IsNullOrEmpty(tenantRfc)) return Results.BadRequest("Falta X-Tenant-RFC");
    var (fileBytes, hash) = await backupService.GenerarRespaldoAsync(tenantRfc);
    return Results.File(fileBytes, "application/gzip", $"backup_{tenantRfc}_{DateTime.UtcNow:yyyyMMddHHmmss}.bak");
});

app.MapPost("/api/mantenimiento/respaldos/restaurar", async (IFormFile file, [FromForm] string expectedHash, [FromHeader(Name = "X-Tenant-RFC")] string? tenantRfc, [FromServices] TenantRestoreService restoreService) =>
{
    if (string.IsNullOrEmpty(tenantRfc)) return Results.BadRequest("Falta X-Tenant-RFC");
    if (file == null || file.Length == 0) return Results.BadRequest("Archivo inválido");
    
    using var ms = new MemoryStream();
    await file.CopyToAsync(ms);
    
    try
    {
        await restoreService.RestaurarRespaldoAsync(tenantRfc, ms.ToArray(), expectedHash);
        return Results.Ok(new { message = "Restauración exitosa" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
}).DisableAntiforgery();

app.MapPost("/api/cfdi/ingesta", async (IFormFile file, [FromServices] SatCfdiParserService parserService, [FromServices] EfosWatcherService efosWatcherService, CancellationToken ct) =>
{
    if (file == null || file.Length == 0)
        return Results.BadRequest("No se proporcionó un archivo XML.");

    using var stream = file.OpenReadStream();
    
    CfdiMetadatos metadatos;
    try
    {
        metadatos = parserService.ParsearXml(stream);
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(ex.Message);
    }
    
    var validacionEmisor = await efosWatcherService.ValidarRfcAsync(metadatos.RfcEmisor, ct);
    if (validacionEmisor.EsRiesgoCritico)
    {
        return Results.UnprocessableEntity(new { Error = "El emisor se encuentra en la lista negra (Art 69-B CFF).", Detalles = validacionEmisor });
    }
    return Results.Ok(metadatos);
}).DisableAntiforgery();

app.MapPost("/api/conciliacion/auto-match", async (IFormFile file, [FromServices] LectorExtractosBancariosService lector, [FromServices] MotorConciliacionService motor, CancellationToken ct) =>
{
    if (file == null || file.Length == 0) return Results.BadRequest("Falta archivo CSV bancario");

    using var stream = file.OpenReadStream();
    var movimientos = lector.LeerCsv(stream);

    var resultados = new List<object>();
    var regexComision = new System.Text.RegularExpressions.Regex(@"COM.*SPEI|MANEJO.*CUENTA|COMISION.*TPV", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    foreach (var mov in movimientos)
    {
        // Generación automática de pólizas para comisiones
        if (regexComision.IsMatch(mov.ConceptoBancario))
        {
            resultados.Add(new {
                Banco = mov,
                Status = "Auto-Póliza Generada",
                Score = 100,
                Justificacion = "Regex match para comisiones bancarias"
            });
            continue;
        }

        // Mock de partida contable para demostración del evaluador (en producción saldría del DbContext)
        var partidaMock = new PartidaContableBancos(
            Id: Guid.NewGuid(),
            Fecha: mov.Fecha,
            Monto: Math.Abs(mov.Monto),
            ReferenciaPóliza: mov.ClaveRastreoSpei,
            ConceptoPóliza: mov.ConceptoBancario,
            UuidFiscalVinculado: Guid.NewGuid()
        );

        var score = motor.EvaluarCoincidencia(mov, partidaMock, Math.Abs(mov.Monto));
        
        resultados.Add(new {
            Banco = mov,
            Libro = partidaMock,
            Status = score.EsAutoMatch ? "Reconciled" : "Suggested",
            Score = score.TotalPuntos,
            Justificacion = score.Justificacion
        });
    }

    return Results.Ok(resultados);
}).DisableAntiforgery();

app.MapGet("/api/reportes/balanza-sat", ([FromQuery] int ejercicio, [FromQuery] int mes, [FromQuery] string tipoEnvio, [FromServices] BalanzaSatXmlGeneratorService balanzaService) =>
{
    // Datos mock para rendimiento
    var cuentasMock = new List<RenglonBalanzaDto>
    {
        new("100-000", "101.01", 10000m, 5000m, 2000m, 13000m),
        new("200-000", "201.01", 5000m, 0m, 1000m, 6000m)
    };
    var xml = balanzaService.GenerarXmlBalanza("XAXX010101000", ejercicio, mes, tipoEnvio, cuentasMock);
    return Results.Text(xml, "application/xml");
});

app.MapGet("/api/reportes/balance-general", () =>
{
    return Results.Ok(new {
        Estructura = "NIF B-6",
        Activo = new { Circulante = 100000, NoCirculante = 50000, VariacionAnterior = 10000, VariacionPorcentaje = 7.14 },
        Pasivo = new { CortoPlazo = 30000, LargoPlazo = 20000, VariacionAnterior = -5000, VariacionPorcentaje = -9.09 },
        Capital = new { Contable = 100000 }
    });
});

app.MapGet("/api/reportes/estado-resultados", () =>
{
    return Results.Ok(new {
        Estructura = "NIF B-3",
        VentasNetas = 200000,
        CostoVentas = 100000,
        AnalisisVertical = new { CostoVentas = "50%", UtilidadBruta = "50%" }
    });
});

app.MapGet("/api/reportes/auxiliar-cuenta/{cuentaId}", (string cuentaId) =>
{
    return Results.Ok(new {
        Cuenta = cuentaId,
        Historial = new[] {
            new { Fecha = "2026-09-01", Concepto = "Saldo Inicial", Cargo = 0, Abono = 0, SaldoProgresivo = 10000 },
            new { Fecha = "2026-09-10", Concepto = "Pago Proveedor", Cargo = 0, Abono = 1500, SaldoProgresivo = 8500 }
        }
    });
});

app.MapPost("/api/nomina/contabilizar-lote", async (HttpRequest request, NominaCfdiParserService parser, ContabilizadorNominaService contabilizador, AppDbContext db, HttpContext ctx) =>
{
    var tenantRfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";

    if (!request.HasFormContentType || request.Form.Files.Count == 0)
        return Results.BadRequest("No se envió ningún archivo.");

    var file = request.Form.Files[0];
    if (file.ContentType != "application/zip" && !file.FileName.EndsWith(".zip"))
        return Results.BadRequest("Se requiere un archivo .zip");

    var recibos = new List<ReciboNominaResult>();
    int ejercicio = DateTime.UtcNow.Year;
    int mes = DateTime.UtcNow.Month;

    using (var stream = file.OpenReadStream())
    using (var archive = new System.IO.Compression.ZipArchive(stream))
    {
        foreach (var entry in archive.Entries)
        {
            if (entry.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                using var entryStream = entry.Open();
                using var reader = new StreamReader(entryStream);
                var xml = await reader.ReadToEndAsync();
                
                try
                {
                    var result = parser.ParseXml(xml);
                    if (result.NetoPagado > 0)
                        recibos.Add(result);
                }
                catch { /* Ignore parse errors on individual files */ }
            }
        }
    }

    if (!recibos.Any()) return Results.BadRequest("No se encontraron XMLs válidos.");

    var poliza = contabilizador.ContabilizarLote(recibos, tenantRfc, ejercicio, mes);
    db.Polizas.Add(poliza);
    await db.SaveChangesAsync();

    return Results.Ok(new 
    {
        PolizaId = poliza.Id,
        TotalRecibos = recibos.Count,
        Resumen = new 
        {
            Percepciones = recibos.Sum(r => r.TotalPercepciones),
            Isr = recibos.Sum(r => r.RetencionIsr),
            Imss = recibos.Sum(r => r.RetencionImss),
            NetoPagado = recibos.Sum(r => r.NetoPagado)
        },
        Poliza = poliza
    });
});

app.MapGet("/api/inventarios/kardex/{articuloId}", async (Guid articuloId, string? desde, string? hasta, AppDbContext db, HttpContext ctx) =>
{
    var tenantRfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";
    
    var articulo = await db.Articulos.FirstOrDefaultAsync(a => a.Id == articuloId && a.EntidadRfc == tenantRfc);
    if (articulo == null) return Results.NotFound("Artículo no encontrado");

    var query = db.MovimientosKardex.Where(m => m.ArticuloId == articuloId);
    
    if (DateTimeOffset.TryParse(desde, out var f1))
        query = query.Where(m => m.Fecha >= f1);
        
    if (DateTimeOffset.TryParse(hasta, out var f2))
        query = query.Where(m => m.Fecha <= f2);

    var movimientos = await query.OrderBy(m => m.Fecha).ThenBy(m => m.Id).ToListAsync();

    return Results.Ok(new 
    {
        Articulo = articulo,
        Movimientos = movimientos
    });
});

app.MapGet("/api/fiscal/anual/ajuste-inflacion", async (int ejercicio, decimal inpcActual, decimal inpcAnterior, AjusteAnualInflacionService service, HttpContext ctx) =>
{
    var tenantRfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";
    var res = await service.CalcularAjusteAnualAsync(tenantRfc, ejercicio, inpcActual, inpcAnterior);
    return Results.Ok(res);
});

app.MapGet("/api/fiscal/anual/cufin-cuca", (int ejercicio, decimal cufinAnt, decimal cucaAnt, decimal inpcActual, decimal inpcAnterior, decimal ufin, decimal aportaciones, decimal dividendos, decimal reducciones, CufinCucaService service) =>
{
    var res = service.CalcularActualizacionAnual(ejercicio, cufinAnt, cucaAnt, inpcActual, inpcAnterior, ufin, aportaciones, dividendos, reducciones);
    return Results.Ok(res);
});

app.MapGet("/api/fiscal/anual/conciliacion", (decimal utilidad, decimal ajusteAcum, decimal ajusteDed, decimal depCont, decimal depFis, decimal noDed, ConciliacionContableFiscalService service) =>
{
    var res = service.GenerarConciliacion(utilidad, ajusteAcum, ajusteDed, depCont, depFis, noDed);
    return Results.Ok(res);
});

app.MapGet("/api/pm/rentabilidad", async (int mes, int ejercicio, PracticeManagementService service) =>
{
    var res = await service.ObtenerRentabilidadClientesAsync(mes, ejercicio);
    return Results.Ok(res);
}).RequireAuthorization("SoloAdministradores");

app.MapPost("/api/portal/subir-documento", async (IFormFile file, string tipo, PracticeManagementService service, HttpContext ctx) =>
{
    var rfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";
    var doc = await service.SubirDocumentoClienteAsync(rfc, file, tipo);
    return Results.Ok(doc);
}); // En el mundo real, requiere rol ClienteExterno o Contador

app.MapGet("/api/portal/documentos", async (PracticeManagementService service, HttpContext ctx) =>
{
    var rfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";
    var docs = await service.ListarDocumentosClienteAsync(rfc);
    return Results.Ok(docs);
});

app.MapPost("/api/copiloto/consulta", async (SistemaContable.Api.Services.CopilotoFinancieroService service, HttpContext ctx) =>
{
    using var reader = new System.IO.StreamReader(ctx.Request.Body);
    var body = await reader.ReadToEndAsync();
    var payload = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(body);
    var prompt = payload?["prompt"] ?? "";
    
    var tenantRfc = ctx.Request.Headers["X-Tenant-RFC"].FirstOrDefault() ?? "AAA010101AAA";
    
    try
    {
        var res = await service.ConsultarAsync(prompt, tenantRfc);
        return Results.Ok(res);
    }
    catch (UnauthorizedAccessException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapPost("/api/exportar/excel", ([FromBody] List<SistemaContable.Api.Export.RenglonBalanzaExportDto> datos, [FromServices] SistemaContable.Api.Export.CleanExcelExporterService exporter) =>
{
    if (datos == null || !datos.Any()) return Results.BadRequest("No hay datos para exportar.");
    
    var fileBytes = exporter.ExportarBalanza(datos, "EMPRESA MOCK SA DE CV", 9, 2026);
    return Results.File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Balanza.xlsx");
});

app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (InvalidOperationException ex)
    {
        context.Response.StatusCode = 400;
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync(ex.Message);
    }
});

app.UseCors("AllowAll");

app.MapPost("/api/polizas", async ([FromBody] SistemaContable.Domain.Entities.Poliza poliza, [FromServices] SistemaContable.Api.Data.AppDbContext db) =>
{
    // Simular retardo para hacer la condicion de carrera mas obvia en la prueba de carga
    await Task.Delay(250); 
    poliza.Id = Guid.NewGuid();
    db.Polizas.Add(poliza);
    await db.SaveChangesAsync();
    return Results.Ok(new { Mensaje = "Póliza guardada exitosamente.", Poliza = poliza });
});

app.MapGet("/api/analitica/estado-resultados-segmentado", async ([FromQuery] int ejercicio, [FromQuery] int mes, [FromQuery] string centroCostosId, [FromQuery] string cuentaId, [FromServices] SistemaContable.Api.Services.ControlPresupuestalService svc) =>
{
    var resultado = await svc.ObtenerEstadoSegmentadoAsync(ejercicio, mes, centroCostosId, cuentaId);
    return Results.Ok(resultado);
});

app.MapGet("/api/fiscal/diot/exportar", ([FromQuery] int periodo, [FromQuery] int ejercicio, [FromServices] SistemaContable.Api.Services.DiotExportService diotService) =>
{
    var proveedoresMock = new List<SistemaContable.Api.Services.ProveedorDiotDto>
    {
        new("GOMP890101XYZ", 15000m, 0, 0),
        new("MME920101QWE", 5000m, 0, 533m)
    };
    
    var txt = diotService.GenerarLayoutDiot(proveedoresMock);
    var bytes = System.Text.Encoding.UTF8.GetBytes(txt);
    return Results.File(bytes, "text/plain", $"DIOT_{ejercicio}_{periodo:D2}.txt");
});

app.MapPost("/api/activos/calcular-cierre-mes", ([FromQuery] int ejercicio, [FromQuery] int mes, [FromBody] List<SistemaContable.Domain.Entities.ActivoFijo> activos, [FromServices] SistemaContable.Api.Services.DepreciacionService svc) =>
{
    var resultado = svc.CalcularCierre(activos, ejercicio, mes);
    return Results.Ok(resultado);
});

app.MapPost("/api/auth/login", ([FromServices] SistemaContable.Api.Services.TokenService tokenService) => 
{
    // Mock login that returns a token for multiple companies
    var token = tokenService.GenerateToken("user-123", "ContadorGeneral", new List<string> { "RFC-AAA", "RFC-BBB" });
    return Results.Ok(new { Token = token });
});

app.MapPost("/api/auth/switch-tenant", (SistemaContable.Api.Services.SwitchTenantRequest req, [FromServices] SistemaContable.Api.Services.TokenService tokenService, HttpContext context) =>
{
    var user = context.User;
    if (user.Identity == null || !user.Identity.IsAuthenticated)
    {
        return Results.Unauthorized();
    }

    // Comprobar que el usuario tiene acceso a este tenant
    var rfcsPermitidos = user.Claims.Where(c => c.Type == "TenantRfc").Select(c => c.Value).ToList();
    if (!rfcsPermitidos.Contains(req.RfcTarget))
    {
        return Results.Forbid();
    }

    var userId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "unknown";
    var role = user.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "AuxiliarContable";

    var newToken = tokenService.GenerateToken(userId, role, rfcsPermitidos);
    return Results.Ok(new { Token = newToken, TenantId = req.RfcTarget });
}).RequireAuthorization();

app.MapGet("/api/polizas/test-auth", ([FromServices] SistemaContable.Api.Data.AppDbContext db) =>
{
    var polizas = db.Polizas.ToList();
    return Results.Ok(polizas);
}).RequireAuthorization(policy => policy.RequireRole("ContadorGeneral", "AuditorExterno"));

app.MapPost("/api/cierre-anual/validar", async ([FromQuery] int ejercicio, [FromServices] SistemaContable.Api.Services.CierreEjercicioService svc) =>
{
    var errores = await svc.ValidarCierreAsync(ejercicio);
    return Results.Ok(new { Valido = errores.Count == 0, Errores = errores });
}).RequireAuthorization();

app.MapPost("/api/cierre-anual/previsualizar", async ([FromQuery] int ejercicio, [FromServices] SistemaContable.Api.Services.CierreEjercicioService svc) =>
{
    var poliza = await svc.PrevisualizarPolizaCierreAsync(ejercicio);
    return Results.Ok(poliza);
}).RequireAuthorization();

app.MapPost("/api/cierre-anual/ejecutar", async ([FromQuery] int ejercicio, [FromServices] SistemaContable.Api.Services.CierreEjercicioService svc, HttpContext context) =>
{
    var userIdString = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (!Guid.TryParse(userIdString, out Guid userId)) userId = Guid.Empty;

    await svc.EjecutarCierreAsync(ejercicio, userId);
    return Results.Ok(new { Mensaje = "Cierre anual ejecutado exitosamente. Póliza de Resultados y Apertura generadas." });
}).RequireAuthorization(policy => policy.RequireRole("Administrador", "ContadorGeneral"));

// SignalR Endpoints
app.MapHub<SistemaContable.Api.Hubs.ContableHub>("/hubs/contable");

app.MapPost("/api/test/fire-efo", async (Microsoft.AspNetCore.SignalR.IHubContext<SistemaContable.Api.Hubs.ContableHub> hubContext) =>
{
    await hubContext.Clients.All.SendAsync("EfoAlertaCritica", new {
        Proveedor = "SERVICIOS FANTASMAS S.A. DE C.V.",
        Rfc = "SEF990101XX1",
        PolizaId = "P-1029",
        Mensaje = "El proveedor acaba de ser publicado en la lista negra del SAT (Art 69-B)."
    });
    return Results.Ok(new { Fired = true });
});

app.MapPost("/api/test/fire-cfdi", async (Microsoft.AspNetCore.SignalR.IHubContext<SistemaContable.Api.Hubs.ContableHub> hubContext) =>
{
    await hubContext.Clients.All.SendAsync("CfdiCanceladoAlerta", new {
        Uuid = "A123-B456-C789",
        PolizaId = "P-2048",
        Emisor = "PROVEEDOR REAL S.A.",
        Mensaje = "El SAT reporta que este CFDI fue cancelado por el emisor."
    });
    return Results.Ok(new { Fired = true });
});

app.MapPost("/api/test/fire-conciliacion", async (Microsoft.AspNetCore.SignalR.IHubContext<SistemaContable.Api.Hubs.ContableHub> hubContext) =>
{
    await hubContext.Clients.All.SendAsync("ConciliacionCompletada", new {
        Cuenta = "102.01.01",
        PartidasConciliadas = 45,
        Efectividad = "98%",
        Mensaje = "Autoconciliación masiva finalizada con éxito."
    });
    return Results.Ok(new { Fired = true });
});

// ENDPOINTS CSD Y SELLADO XML
app.MapPost("/api/seguridad/csd/cargar", async (Microsoft.AspNetCore.Http.IFormFile cerFile, Microsoft.AspNetCore.Http.IFormFile keyFile, [FromForm] string password, [FromServices] SistemaContable.Api.Services.CertificadoSelloDigitalService csdService) =>
{
    using var cerStream = new System.IO.MemoryStream();
    await cerFile.CopyToAsync(cerStream);
    
    using var keyStream = new System.IO.MemoryStream();
    await keyFile.CopyToAsync(keyStream);

    try
    {
        var csd = await csdService.CargarCsdAsync(cerStream.ToArray(), keyStream.ToArray(), password);
        return Results.Ok(new { Mensaje = "Certificado cargado exitosamente", Rfc = csd.EntidadRfc, NumeroSerie = csd.NumeroSerie, Vigencia = csd.FechaFin });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { Error = ex.Message });
    }
}).RequireAuthorization().DisableAntiforgery();

app.MapPost("/api/fiscal/anexo24/sellar-paquete", async ([FromBody] string xmlContent, [FromServices] SistemaContable.Api.Services.SatXmlSignerService signer) =>
{
    try
    {
        string sellado = await signer.SellarXmlAnexo24Async(xmlContent);
        return Results.Ok(new { XmlSellado = sellado });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { Error = ex.Message });
    }
}).RequireAuthorization();

// ENDPOINTS NIF B-15 REVALUACIÓN CAMBIARIA
app.MapPost("/api/monedas/calcular-revaluacion-cierre", async ([FromQuery] int ejercicio, [FromQuery] int mes, [FromServices] SistemaContable.Api.Services.RevaluacionCambiariaService svc) => 
{
    var resultado = await svc.CalcularRevaluacionAsync(ejercicio, mes);
    return Results.Ok(resultado);
});

app.MapPost("/api/monedas/generar-poliza-revaluacion", async ([FromQuery] int ejercicio, [FromQuery] int mes, [FromQuery] bool reversion, HttpContext ctx, [FromServices] SistemaContable.Api.Services.RevaluacionCambiariaService svc) => 
{
    var userId = Guid.Empty; // Mock
    var poliza = await svc.GenerarPolizaRevaluacionAsync(ejercicio, mes, userId, reversion);
    return Results.Ok(new { Mensaje = "Póliza de revaluación generada con éxito.", Poliza = poliza });
});

// ENDPOINTS AUDITORÍA FISCAL CONTINUA
app.MapGet("/api/fiscal/auditoria/discrepancias", async ([FromQuery] int ejercicio, [FromQuery] int mes, [FromServices] AppDbContext db, HttpContext context) => 
{
    var tenantProvider = context.RequestServices.GetRequiredService<SistemaContable.Api.Services.ITenantProvider>();
    var rfc = tenantProvider.TenantId;
    
    var discrepancias = await db.DiscrepanciasFiscales
        .Where(d => d.EntidadRfc == rfc && d.Ejercicio == ejercicio && d.Mes == mes)
        .OrderByDescending(d => d.FechaDeteccion)
        .ToListAsync();

    return Results.Ok(discrepancias);
});

// ENDPOINTS ANEXO 24 CONTABILIDAD ELECTRÓNICA
app.MapGet("/api/fiscal/anexo24/polizas-xml", async ([FromQuery] int ejercicio, [FromQuery] int mes, [FromQuery] string tipoSolicitud, [FromQuery] string? numOrden, [FromServices] SistemaContable.Api.Services.ContabilidadElectronicaXmlService svc) => 
{
    var (xml, warnings) = await svc.GenerarPolizasXmlAsync(ejercicio, mes, tipoSolicitud, numOrden ?? "");
    return Results.Ok(new { Xml = xml, Warnings = warnings });
});

app.MapGet("/api/fiscal/anexo24/auxiliar-cuentas-xml", async ([FromQuery] int ejercicio, [FromQuery] int mes, [FromQuery] string cuentaInicio, [FromQuery] string cuentaFin, [FromServices] SistemaContable.Api.Services.ContabilidadElectronicaXmlService svc) => 
{
    var (xml, warnings) = await svc.GenerarAuxiliarCuentasXmlAsync(ejercicio, mes, cuentaInicio, cuentaFin);
    return Results.Ok(new { Xml = xml, Warnings = warnings });
});

app.MapGet("/api/fiscal/anexo24/auxiliar-folios-xml", async ([FromQuery] int ejercicio, [FromQuery] int mes, [FromServices] SistemaContable.Api.Services.ContabilidadElectronicaXmlService svc) => 
{
    var (xml, warnings) = await svc.GenerarAuxiliarFoliosXmlAsync(ejercicio, mes);
    return Results.Ok(new { Xml = xml, Warnings = warnings });
});

app.MapPost("/api/fiscal/anexo24/validar-xsd", ([FromBody] SistemaContable.Api.Services.ValidacionXsdRequest req, [FromServices] SistemaContable.Api.Services.ContabilidadElectronicaXmlService svc) =>
{
    var warnings = svc.ValidarXmlContraXsd(req.XmlContent, req.XsdContent);
    return Results.Ok(new { Errors = warnings });
});

// ENDPOINTS CHAT Y NOTIFICACIONES
app.MapGet("/api/notificaciones", async ([FromServices] SistemaContable.Api.Data.AppDbContext db) =>
{
    return Results.Ok(db.Notificaciones.OrderByDescending(n => n.FechaCreacion).Take(10));
});

app.MapPost("/api/notificaciones/{id}/leer", async (Guid id, [FromServices] SistemaContable.Api.Data.AppDbContext db) =>
{
    var notif = await db.Notificaciones.FindAsync(id);
    if (notif != null) { notif.Leida = true; await db.SaveChangesAsync(); }
    return Results.Ok();
});

app.MapGet("/api/chat/{userId}", async (string userId, [FromServices] SistemaContable.Api.Data.AppDbContext db) =>
{
    var testUser = "TestUser";
    var mensajes = db.MensajesChat.Where(m => (m.AutorId == userId && m.ReceptorId == testUser) || (m.AutorId == testUser && m.ReceptorId == userId)).OrderBy(m => m.FechaEnvio).Take(50);
    return Results.Ok(mensajes);
});

// Run seeder
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SistemaContable.Api.Data.AppDbContext>();
    await SistemaContable.Api.Data.DbSeeder.SeedAsync(db);
}

app.Run();

public partial class Program { }
