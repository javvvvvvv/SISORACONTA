using Microsoft.EntityFrameworkCore;
using SistemaContable.Domain.Entities;
using SistemaContable.Infrastructure.Interceptors;

namespace SistemaContable.Api.Data;

public class AppDbContext : DbContext
{
    private readonly InmutabilidadPolizaInterceptor _inmutabilidadInterceptor;
    private readonly SistemaContable.Api.Services.ITenantProvider? _tenantProvider;

    public AppDbContext(DbContextOptions<AppDbContext> options, InmutabilidadPolizaInterceptor inmutabilidadInterceptor, SistemaContable.Api.Services.ITenantProvider? tenantProvider = null) 
        : base(options)
    {
        _inmutabilidadInterceptor = inmutabilidadInterceptor;
        _tenantProvider = tenantProvider;
    }

    public string CurrentTenantId => _tenantProvider?.TenantId ?? string.Empty;

    public DbSet<CatCuenta> CatCuentas { get; set; } = null!;
    public DbSet<Poliza> Polizas { get; set; } = null!;
    public DbSet<PolizaDetalle> PolizaDetalles { get; set; } = null!;
    public DbSet<EfoListaNegra> EfosListaNegra { get; set; } = null!;
    public DbSet<CentroCostos> CentrosCostos { get; set; } = null!;
    public DbSet<PresupuestoCuenta> PresupuestosCuentas { get; set; } = null!;
    public DbSet<Articulo> Articulos { get; set; } = null!;
    public DbSet<MovimientoKardex> MovimientosKardex { get; set; } = null!;
    public DbSet<CapaPeps> CapasPeps { get; set; } = null!;
    public DbSet<TareaFiscal> TareasFiscales { get; set; }
    public DbSet<Timesheet> Timesheets { get; set; }
    public DbSet<DocumentoCliente> DocumentosClientes { get; set; }
    public DbSet<TenantCsd> TenantCsds { get; set; } = null!;

    public DbSet<ComentarioContextual> Comentarios { get; set; }
    public DbSet<TareaColaborativa> TareasColaborativas { get; set; }
    public DbSet<MensajeChatInterno> MensajesChat { get; set; } = null!;
    public DbSet<Notificacion> Notificaciones { get; set; } = null!;
    public DbSet<ReglaContabilizacion> ReglasContabilizacion { get; set; } = null!;
    public DbSet<TipoCambio> TiposCambio { get; set; } = null!;
    public DbSet<Cfdi> Cfdis { get; set; } = null!;
    public DbSet<DiscrepanciaFiscal> DiscrepanciasFiscales { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_inmutabilidadInterceptor);
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatCuenta>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Version).HasColumnName("xmin").HasColumnType("xid").IsRowVersion();
            entity.HasOne(e => e.CuentaPadre)
                  .WithMany(e => e.Subcuentas)
                  .HasForeignKey(e => e.CuentaPadreId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Poliza>(entity =>
        {
            entity.Property(e => e.Version).HasColumnName("xmin").HasColumnType("xid").IsRowVersion();
            entity.HasKey(e => e.Id);
            if (_tenantProvider != null)
            {
                entity.HasQueryFilter(p => p.EntidadRfc == this.CurrentTenantId);
            }
        });

        modelBuilder.Entity<Articulo>(entity =>
        {
            entity.HasKey(e => e.Id);
            if (_tenantProvider != null)
            {
                entity.HasQueryFilter(a => a.EntidadRfc == this.CurrentTenantId);
            }
        });

        modelBuilder.Entity<TareaFiscal>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(t => t.EntidadRfc == this.CurrentTenantId);
        });
        
        modelBuilder.Entity<Timesheet>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(t => t.EntidadRfc == this.CurrentTenantId);
        });

        modelBuilder.Entity<DocumentoCliente>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(d => d.EntidadRfc == this.CurrentTenantId);
        });

        modelBuilder.Entity<ComentarioContextual>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(c => c.EntidadRfc == this.CurrentTenantId);
        });

        modelBuilder.Entity<TareaColaborativa>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(t => t.EntidadRfc == this.CurrentTenantId);
        });

        modelBuilder.Entity<ReglaContabilizacion>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(r => r.EntidadRfc == this.CurrentTenantId);
        });

        modelBuilder.Entity<Cfdi>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(c => c.EntidadRfc == this.CurrentTenantId);
        });

        modelBuilder.Entity<DiscrepanciaFiscal>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(d => d.EntidadRfc == this.CurrentTenantId);
        });

        modelBuilder.Entity<MensajeChatInterno>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(m => m.EntidadRfc == this.CurrentTenantId);
        });

        modelBuilder.Entity<Notificacion>(entity =>
        {
            if (_tenantProvider != null)
                entity.HasQueryFilter(n => n.EntidadRfc == this.CurrentTenantId);
        });



        modelBuilder.Entity<PolizaDetalle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(d => d.Poliza)
                  .WithMany(p => p.Detalles)
                  .HasForeignKey(d => d.PolizaId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Cuenta)
                  .WithMany(c => c.Movimientos)
                  .HasForeignKey(d => d.CuentaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EfoListaNegra>(entity =>
        {
            entity.HasKey(e => e.Rfc); // Rfc as PK
        });

        base.OnModelCreating(modelBuilder);
    }
}
