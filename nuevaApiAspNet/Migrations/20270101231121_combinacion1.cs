using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace nuevaApiAspNet.Migrations
{
    /// <inheritdoc />
    public partial class combinacion1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductoAtributo_idValor",
                table: "ProductoAtributo");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoAtributo_idValor_idProducto",
                table: "ProductoAtributo",
                columns: new[] { "idValor", "idProducto" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductoAtributo_idValor_idProducto",
                table: "ProductoAtributo");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoAtributo_idValor",
                table: "ProductoAtributo",
                column: "idValor");
        }
    }
}
