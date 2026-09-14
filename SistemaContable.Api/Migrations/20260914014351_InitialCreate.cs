using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaContable.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CatCuentas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoCuenta = table.Column<string>(type: "text", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Nivel = table.Column<int>(type: "integer", nullable: false),
                    Naturaleza = table.Column<char>(type: "character(1)", nullable: false),
                    CuentaPadreId = table.Column<Guid>(type: "uuid", nullable: true),
                    CodigoAgrupadorSat = table.Column<string>(type: "text", nullable: false),
                    PermiteMovimientos = table.Column<bool>(type: "boolean", nullable: false),
                    MonedaId = table.Column<string>(type: "text", nullable: false),
                    Activa = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatCuentas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CatCuentas_CatCuentas_CuentaPadreId",
                        column: x => x.CuentaPadreId,
                        principalTable: "CatCuentas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Polizas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EntidadRfc = table.Column<string>(type: "text", nullable: false),
                    Ejercicio = table.Column<int>(type: "integer", nullable: false),
                    Periodo = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    Folio = table.Column<int>(type: "integer", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Concepto = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<int>(type: "integer", nullable: false),
                    TotalCargos = table.Column<decimal>(type: "numeric", nullable: false),
                    TotalAbonos = table.Column<decimal>(type: "numeric", nullable: false),
                    CreadoPorUsuarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Polizas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PolizaDetalles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PolizaId = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeroPartida = table.Column<int>(type: "integer", nullable: false),
                    CuentaId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConceptoPartida = table.Column<string>(type: "text", nullable: true),
                    Debe = table.Column<decimal>(type: "numeric", nullable: false),
                    Haber = table.Column<decimal>(type: "numeric", nullable: false),
                    MonedaId = table.Column<string>(type: "text", nullable: false),
                    TipoCambio = table.Column<decimal>(type: "numeric", nullable: false),
                    ImporteExtranjero = table.Column<decimal>(type: "numeric", nullable: false),
                    CentroCostosId = table.Column<string>(type: "text", nullable: true),
                    UuidCfdi = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolizaDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PolizaDetalles_CatCuentas_CuentaId",
                        column: x => x.CuentaId,
                        principalTable: "CatCuentas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PolizaDetalles_Polizas_PolizaId",
                        column: x => x.PolizaId,
                        principalTable: "Polizas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CatCuentas_CuentaPadreId",
                table: "CatCuentas",
                column: "CuentaPadreId");

            migrationBuilder.CreateIndex(
                name: "IX_PolizaDetalles_CuentaId",
                table: "PolizaDetalles",
                column: "CuentaId");

            migrationBuilder.CreateIndex(
                name: "IX_PolizaDetalles_PolizaId",
                table: "PolizaDetalles",
                column: "PolizaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PolizaDetalles");

            migrationBuilder.DropTable(
                name: "CatCuentas");

            migrationBuilder.DropTable(
                name: "Polizas");
        }
    }
}
