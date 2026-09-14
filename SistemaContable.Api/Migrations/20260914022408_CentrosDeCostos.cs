using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaContable.Api.Migrations
{
    /// <inheritdoc />
    public partial class CentrosDeCostos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CentrosCostos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "text", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Nivel = table.Column<int>(type: "integer", nullable: false),
                    PadreId = table.Column<Guid>(type: "uuid", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CentrosCostos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EfosListaNegra",
                columns: table => new
                {
                    Rfc = table.Column<string>(type: "text", nullable: false),
                    NombreRazonSocial = table.Column<string>(type: "text", nullable: false),
                    Situacion = table.Column<string>(type: "text", nullable: false),
                    FechaPublicacionDof = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EfosListaNegra", x => x.Rfc);
                });

            migrationBuilder.CreateTable(
                name: "PresupuestosCuentas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CuentaId = table.Column<string>(type: "text", nullable: false),
                    CentroCostosId = table.Column<string>(type: "text", nullable: false),
                    Ejercicio = table.Column<int>(type: "integer", nullable: false),
                    Mes = table.Column<int>(type: "integer", nullable: false),
                    MontoPresupuestado = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresupuestosCuentas", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CentrosCostos");

            migrationBuilder.DropTable(
                name: "EfosListaNegra");

            migrationBuilder.DropTable(
                name: "PresupuestosCuentas");
        }
    }
}
