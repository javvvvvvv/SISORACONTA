using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaContable.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditoriaFiscalContinua : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cfdis",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EntidadRfc = table.Column<string>(type: "text", nullable: false),
                    Uuid = table.Column<Guid>(type: "uuid", nullable: false),
                    EmisorRfc = table.Column<string>(type: "text", nullable: false),
                    ReceptorRfc = table.Column<string>(type: "text", nullable: false),
                    Total = table.Column<decimal>(type: "numeric", nullable: false),
                    Subtotal = table.Column<decimal>(type: "numeric", nullable: false),
                    Iva = table.Column<decimal>(type: "numeric", nullable: false),
                    RetencionesIsr = table.Column<decimal>(type: "numeric", nullable: false),
                    RetencionesIva = table.Column<decimal>(type: "numeric", nullable: false),
                    MetodoPago = table.Column<string>(type: "text", nullable: false),
                    FormaPago = table.Column<string>(type: "text", nullable: false),
                    TipoComprobante = table.Column<string>(type: "text", nullable: false),
                    EstatusSat = table.Column<string>(type: "text", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cfdis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiscrepanciasFiscales",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EntidadRfc = table.Column<string>(type: "text", nullable: false),
                    Ejercicio = table.Column<int>(type: "integer", nullable: false),
                    Mes = table.Column<int>(type: "integer", nullable: false),
                    Categoria = table.Column<string>(type: "text", nullable: false),
                    UuidCfdi = table.Column<Guid>(type: "uuid", nullable: true),
                    Detalles = table.Column<string>(type: "text", nullable: false),
                    FechaDeteccion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Estatus = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiscrepanciasFiscales", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cfdis");

            migrationBuilder.DropTable(
                name: "DiscrepanciasFiscales");
        }
    }
}
