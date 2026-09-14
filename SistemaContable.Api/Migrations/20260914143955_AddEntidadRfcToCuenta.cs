using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaContable.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddEntidadRfcToCuenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EntidadRfc",
                table: "CatCuentas",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ReglasContabilizacion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EntidadRfc = table.Column<string>(type: "text", nullable: false),
                    RfcContraparte = table.Column<string>(type: "text", nullable: false),
                    ClaveProdServSat = table.Column<string>(type: "text", nullable: false),
                    CuentaContableId = table.Column<Guid>(type: "uuid", nullable: false),
                    CentroCostosId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReglasContabilizacion", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReglasContabilizacion");

            migrationBuilder.DropColumn(
                name: "EntidadRfc",
                table: "CatCuentas");
        }
    }
}
