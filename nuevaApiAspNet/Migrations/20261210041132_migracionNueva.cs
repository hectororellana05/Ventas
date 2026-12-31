using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace nuevaApiAspNet.Migrations
{
    /// <inheritdoc />
    public partial class migracionNueva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Detalles_Productos_producto",
                table: "Detalles");

            migrationBuilder.DropForeignKey(
                name: "FK_Detalles_Ventas_venta",
                table: "Detalles");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Categoria_categoria",
                table: "Productos");

            migrationBuilder.RenameTable(
                name: "Detalles",
                newName: "detalleVentas");

            migrationBuilder.RenameTable(
                name: "Categoria",
                newName: "Categorias");

            migrationBuilder.RenameIndex(
                name: "IX_Detalles_venta",
                table: "detalleVentas",
                newName: "IX_detalleVentas_venta");

            migrationBuilder.RenameIndex(
                name: "IX_Detalles_producto",
                table: "detalleVentas",
                newName: "IX_detalleVentas_producto");

            migrationBuilder.RenameIndex(
                name: "IX_Categoria_subCategoria",
                table: "Categorias",
                newName: "IX_Categorias_subCategoria");

            migrationBuilder.AddForeignKey(
                name: "FK_detalleVentas_Productos_producto",
                table: "detalleVentas",
                column: "producto",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_detalleVentas_Ventas_venta",
                table: "detalleVentas",
                column: "venta",
                principalTable: "Ventas",
                principalColumn: "VentaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Categorias_categoria",
                table: "Productos",
                column: "categoria",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_detalleVentas_Productos_producto",
                table: "detalleVentas");

            migrationBuilder.DropForeignKey(
                name: "FK_detalleVentas_Ventas_venta",
                table: "detalleVentas");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Categorias_categoria",
                table: "Productos");

            migrationBuilder.RenameTable(
                name: "detalleVentas",
                newName: "Detalles");

            migrationBuilder.RenameTable(
                name: "Categorias",
                newName: "Categoria");

            migrationBuilder.RenameIndex(
                name: "IX_detalleVentas_venta",
                table: "Detalles",
                newName: "IX_Detalles_venta");

            migrationBuilder.RenameIndex(
                name: "IX_detalleVentas_producto",
                table: "Detalles",
                newName: "IX_Detalles_producto");

            migrationBuilder.RenameIndex(
                name: "IX_Categorias_subCategoria",
                table: "Categoria",
                newName: "IX_Categoria_subCategoria");

            migrationBuilder.AddForeignKey(
                name: "FK_Detalles_Productos_producto",
                table: "Detalles",
                column: "producto",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Detalles_Ventas_venta",
                table: "Detalles",
                column: "venta",
                principalTable: "Ventas",
                principalColumn: "VentaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Categoria_categoria",
                table: "Productos",
                column: "categoria",
                principalTable: "Categoria",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
