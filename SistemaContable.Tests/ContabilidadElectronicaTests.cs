using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using SistemaContable.Api.Data;
using SistemaContable.Api.Services;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using SistemaContable.Infrastructure.Interceptors;
using Xunit;

namespace SistemaContable.Tests;

public class ContabilidadElectronicaTests
{
    private readonly AppDbContext _db;
    private readonly Mock<ITenantProvider> _tenantMock;
    private readonly ContabilidadElectronicaXmlService _svc;

    public ContabilidadElectronicaTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _tenantMock = new Mock<ITenantProvider>();
        _tenantMock.Setup(t => t.TenantId).Returns("XAXX010101000");

        _db = new AppDbContext(options, new InmutabilidadPolizaInterceptor(), _tenantMock.Object);
        _svc = new ContabilidadElectronicaXmlService(_db, _tenantMock.Object);
    }

    [Fact]
    public async Task GenerarPolizasXml_ConDatosValidos_GeneraXmlConSintaxisCorrecta()
    {
        // Arrange
        var rfc = "XAXX010101000";
        var poliza = new Poliza
        {
            Id = Guid.NewGuid(),
            EntidadRfc = rfc,
            Folio = 101,
            Fecha = new DateOnly(2026, 9, 15),
            Tipo = TipoPoliza.Ingresos,
            Concepto = "Cobro de factura",
            Ejercicio = 2026,
            Periodo = 9,
            Estado = EstadoPoliza.Posted,
            Detalles = new List<PolizaDetalle>
            {
                new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.NewGuid(), Debe = 1000, Haber = 0, UuidCfdi = Guid.NewGuid() },
                new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.NewGuid(), Debe = 0, Haber = 1000 }
            }
        };
        _db.Polizas.Add(poliza);
        await _db.SaveChangesAsync();

        // Act
        var (xml, warnings) = await _svc.GenerarPolizasXmlAsync(2026, 9, "AF", "ABC1234567/89");

        // Assert
        Assert.NotNull(xml);
        Assert.Contains("Version=\"1.3\"", xml);
        Assert.Contains("TipoSolicitud=\"AF\"", xml);
        Assert.Contains("NumOrden=\"ABC1234567/89\"", xml);
        Assert.Contains("UUID_CFDI", xml);
        
        // El validador local de XDocument nos confirma que la estructura es un XML well-formed.
        // Simularemos el XSD explícito de SAT
        string xsdSimulado = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<xs:schema xmlns:xs=""http://www.w3.org/2001/XMLSchema"" 
           xmlns:PLZ=""http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo"" 
           targetNamespace=""http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo"" 
           elementFormDefault=""qualified"" attributeFormDefault=""unqualified"">
    <xs:element name=""Polizas"">
        <xs:complexType>
            <xs:sequence>
                <xs:element name=""Poliza"" maxOccurs=""unbounded"">
                    <xs:complexType>
                        <xs:sequence>
                            <xs:element name=""Transaccion"" maxOccurs=""unbounded"">
                                <xs:complexType>
                                    <xs:sequence>
                                        <xs:element name=""ComprNal"" minOccurs=""0"" maxOccurs=""unbounded""/>
                                    </xs:sequence>
                                    <xs:attribute name=""NumCta"" type=""xs:string"" use=""required""/>
                                    <xs:attribute name=""Concepto"" type=""xs:string"" use=""required""/>
                                    <xs:attribute name=""Debe"" type=""xs:decimal"" use=""required""/>
                                    <xs:attribute name=""Haber"" type=""xs:decimal"" use=""required""/>
                                    <xs:attribute name=""Moneda"" type=""xs:string"" use=""required""/>
                                </xs:complexType>
                            </xs:element>
                        </xs:sequence>
                        <xs:attribute name=""NumUnIdenPol"" type=""xs:string"" use=""required""/>
                        <xs:attribute name=""Fecha"" type=""xs:date"" use=""required""/>
                        <xs:attribute name=""Concepto"" type=""xs:string"" use=""required""/>
                    </xs:complexType>
                </xs:element>
            </xs:sequence>
            <xs:attribute name=""Version"" type=""xs:string"" use=""required""/>
            <xs:attribute name=""RFC"" type=""xs:string"" use=""required""/>
            <xs:attribute name=""Mes"" type=""xs:string"" use=""required""/>
            <xs:attribute name=""Anio"" type=""xs:integer"" use=""required""/>
            <xs:attribute name=""TipoSolicitud"" type=""xs:string"" use=""required""/>
            <xs:attribute name=""NumOrden"" type=""xs:string""/>
        </xs:complexType>
    </xs:element>
</xs:schema>";

        var validationErrors = _svc.ValidarXmlContraXsd(xml, xsdSimulado);
        
        // Assert: 0 errores estructurales contra el XSD
        Assert.Empty(validationErrors);
    }
}
