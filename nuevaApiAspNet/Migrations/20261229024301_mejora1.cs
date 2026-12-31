using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace nuevaApiAspNet.Migrations
{
    /// <inheritdoc />
    public partial class mejora1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Pagos_IdPago",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas");

            migrationBuilder.RenameColumn(
                name: "IdPago",
                table: "Ventas",
                newName: "idPago");

            migrationBuilder.RenameColumn(
                name: "pago",
                table: "Ventas",
                newName: "IdPago");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas",
                column: "IdPago");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Pagos_IdPago",
                table: "Ventas",
                column: "IdPago",
                principalTable: "Pagos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Pagos_IdPago",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas");

            migrationBuilder.RenameColumn(
                name: "idPago",
                table: "Ventas",
                newName: "IdPago");

            migrationBuilder.RenameColumn(
                name: "IdPago",
                table: "Ventas",
                newName: "pago");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas",
                column: "IdPago");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Pagos_IdPago",
                table: "Ventas",
                column: "IdPago",
                principalTable: "Pagos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
