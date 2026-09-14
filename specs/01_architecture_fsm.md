# Especificación: Motor Transaccional, FSM y Ledger Inmutable en .NET

## 1. Máquina de Estados Finitos (FSM) de la Póliza

El ciclo de vida de cada asiento contable se rige de forma estricta por los siguientes estados discretos:

```csharp
namespace SistemaContable.Domain.Enums;

public enum EstadoPoliza
{
    Draft = 1,      // Borrador: Permite descuadre temporal durante la captura. No afecta saldos.
    Staged = 2,     // Validada: Simetría matemática comprobada; en espera de validación de reglas SAT.
    Posted = 3,     // Asentada: Inmutable; actualiza inmediatamente balanzas, mayor y libros auxiliares.
    Reconciled = 4, // Conciliada: Vinculada a transacción bancaria o complemento REP 2.0.
    Locked = 5      // Bloqueada: Pertenece a un ejercicio contable cerrado normativamente.
}

public enum TipoPoliza
{
    Diario = 1,
    Ingresos = 2,
    Egresos = 3,
    Orden = 4
}
```

## 2. Modelos de Dominio de Entity Framework Core

```csharp
namespace SistemaContable.Domain.Entities;

using SistemaContable.Domain.Enums;

public class CatCuenta
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string CodigoCuenta { get; set; }
    public required string Nombre { get; set; }
    public int Nivel { get; set; }
    public char Naturaleza { get; set; } // 'D' (Deudora), 'A' (Acreedora)
    public Guid? CuentaPadreId { get; set; }
    public CatCuenta? CuentaPadre { get; set; }
    public required string CodigoAgrupadorSat { get; set; } // Anexo 24 SAT
    public bool PermiteMovimientos { get; set; }
    public string MonedaId { get; set; } = "MXN";
    public bool Activa { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<CatCuenta> Subcuentas { get; set; } = new List<CatCuenta>();
    public ICollection<PolizaDetalle> Movimientos { get; set; } = new List<PolizaDetalle>();
}

public class Poliza
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string EntidadRfc { get; set; }
    public int Ejercicio { get; set; }
    public int Periodo { get; set; } // 1 a 12 (meses normales), 13 (ajustes y cierre anual)
    public TipoPoliza Tipo { get; set; }
    public int Folio { get; set; }
    public DateOnly Fecha { get; set; }
    public required string Concepto { get; set; }
    public EstadoPoliza Estado { get; set; } = EstadoPoliza.Draft;
    public decimal TotalCargos { get; private set; }
    public decimal TotalAbonos { get; private set; }
    public Guid CreadoPorUsuarioId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<PolizaDetalle> Detalles { get; set; } = new List<PolizaDetalle>();

    public bool ValidarPartidaDoble()
    {
        TotalCargos = Detalles.Sum(d => d.Debe);
        TotalAbonos = Detalles.Sum(d => d.Haber);
        return Math.Abs(TotalCargos - TotalAbonos) == 0m;
    }

    public void AsentarEnFirme()
    {
        if (Estado == EstadoPoliza.Locked)
            throw new InvalidOperationException("No se puede asentar una póliza en un periodo cerrado.");

        if (!ValidarPartidaDoble())
            throw new InvalidOperationException($"La póliza {Folio} está descuadrada. Debe: {TotalCargos}, Haber: {TotalAbonos}");

        Estado = EstadoPoliza.Posted;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public class PolizaDetalle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PolizaId { get; set; }
    public Poliza Poliza { get; set; } = null!;
    public int NumeroPartida { get; set; }
    public Guid CuentaId { get; set; }
    public CatCuenta Cuenta { get; set; } = null!;
    public string? ConceptoPartida { get; set; }
    public decimal Debe { get; set; }
    public decimal Haber { get; set; }
    public string MonedaId { get; set; } = "MXN";
    public decimal TipoCambio { get; set; } = 1.000000m;
    public decimal ImporteExtranjero { get; set; }
    public string? CentroCostosId { get; set; }
    public Guid? UuidCfdi { get; set; } // Vinculación a nivel partida requerida por SAT
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class AuditTrailEvent
{
    public long Id { get; set; }
    public required string EntidadRfc { get; set; }
    public required string TablaAfectada { get; set; }
    public Guid RegistroId { get; set; }
    public required string Operacion { get; set; } // INSERT, UPDATE, DELETE, POST, LOCK
    public Guid UsuarioId { get; set; }
    public required string IpOrigen { get; set; }
    public string? ValoresAnterioresJson { get; set; }
    public string? ValoresNuevosJson { get; set; }
    public required string HashRegistro { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
```

## 3. Interceptor de EF Core para Inmutabilidad y Auditoría Forense

```csharp
namespace SistemaContable.Infrastructure.Interceptors;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

public class InmutabilidadPolizaInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null) return ValueTask.FromResult(result);

        foreach (var entry in context.ChangeTracker.Entries<Poliza>())
        {
            if (entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
            {
                var estadoOriginal = (EstadoPoliza)entry.OriginalValues[nameof(Poliza.Estado)]!;
                if (estadoOriginal == EstadoPoliza.Posted || estadoOriginal == EstadoPoliza.Locked)
                {
                    // Si ya estaba asentada y no es una operación de bloqueo, impedir la alteración
                    var nuevoEstado = (EstadoPoliza)entry.CurrentValues[nameof(Poliza.Estado)]!;
                    if (entry.State == EntityState.Deleted || nuevoEstado != EstadoPoliza.Locked)
                    {
                        throw new InvalidOperationException(
                            $"Violación de inmutabilidad contable: La póliza con folio {entry.Entity.Folio} está asentada o cerrada y no puede ser editada ni eliminada físicamente.");
                    }
                }
            }
        }

        return ValueTask.FromResult(result);
    }
}
```

## 4. Invariantes Matemáticas del Sistema

1. **Axioma de Balance de Partida Doble**:
$$\left| \sum_{i=1}^{n} \text{Debe}_i - \sum_{j=1}^{m} \text{Haber}_j \right| = 0$$

2. **Axioma de Bimoneda NIF B-15**:
$$\text{ImporteMN} = \text{ImporteME} \times \text{TipoCambio} \quad \pm \epsilon \quad (\epsilon < 0.01)$$
