using System;
using System.Collections.Generic;
using System.Linq;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Domain.Entities;

public class Poliza
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string EntidadRfc { get; set; }
    public int Ejercicio { get; set; }
    public int Periodo { get; set; }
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
    public uint Version { get; set; } // Row version / Concurrency token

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
