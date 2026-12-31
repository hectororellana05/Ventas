using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace nuevaApiAspNet.Migrations
{
    /// <inheritdoc />
    public partial class mejora2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductoAtributo_Productos_IdProducto",
                table: "ProductoAtributo");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductoAtributo_Valor_IdValor",
                table: "ProductoAtributo");

            migrationBuilder.DropForeignKey(
                name: "FK_Valor_Atributo_IdAtributo",
                table: "Valor");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Pagos_IdPago",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Valor_IdAtributo",
                table: "Valor");

            migrationBuilder.DropIndex(
                name: "IX_ProductoAtributo_IdProducto",
                table: "ProductoAtributo");

            migrationBuilder.DropIndex(
                name: "IX_ProductoAtributo_IdValor",
                table: "ProductoAtributo");

            migrationBuilder.DropColumn(
                name: "IdPago",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "IdAtributo",
                table: "Valor");

            migrationBuilder.DropColumn(
                name: "IdProducto",
                table: "ProductoAtributo");

            migrationBuilder.DropColumn(
                name: "IdValor",
                table: "ProductoAtributo");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_idPago",
                table: "Ventas",
                column: "idPago");

            migrationBuilder.CreateIndex(
                name: "IX_Valor_idAtributo",
                table: "Valor",
                column: "idAtributo");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoAtributo_idProducto",
                table: "ProductoAtributo",
                column: "idProducto");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoAtributo_idValor",
                table: "ProductoAtributo",
                column: "idValor");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductoAtributo_Productos_idProducto",
                table: "ProductoAtributo",
                column: "idProducto",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductoAtributo_Valor_idValor",
                table: "ProductoAtributo",
                column: "idValor",
                principalTable: "Valor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Valor_Atributo_idAtributo",
                table: "Valor",
                column: "idAtributo",
                principalTable: "Atributo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Pagos_idPago",
                table: "Ventas",
                column: "idPago",
                principalTable: "Pagos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductoAtributo_Productos_idProducto",
                table: "ProductoAtributo");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductoAtributo_Valor_idValor",
                table: "ProductoAtributo");

            migrationBuilder.DropForeignKey(
                name: "FK_Valor_Atributo_idAtributo",
                table: "Valor");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Pagos_idPago",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_idPago",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Valor_idAtributo",
                table: "Valor");

            migrationBuilder.DropIndex(
                name: "IX_ProductoAtributo_idProducto",
                table: "ProductoAtributo");

            migrationBuilder.DropIndex(
                name: "IX_ProductoAtributo_idValor",
                table: "ProductoAtributo");

            migrationBuilder.AddColumn<int>(
                name: "IdPago",
                table: "Ventas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdAtributo",
                table: "Valor",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdProducto",
                table: "ProductoAtributo",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdValor",
                table: "ProductoAtributo",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas",
                column: "IdPago");

            migrationBuilder.CreateIndex(
                name: "IX_Valor_IdAtributo",
                table: "Valor",
                column: "IdAtributo");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoAtributo_IdProducto",
                table: "ProductoAtributo",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_ProductoAtributo_IdValor",
                table: "ProductoAtributo",
                column: "IdValor");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductoAtributo_Productos_IdProducto",
                table: "ProductoAtributo",
                column: "IdProducto",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductoAtributo_Valor_IdValor",
                table: "ProductoAtributo",
                column: "IdValor",
                principalTable: "Valor",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Valor_Atributo_IdAtributo",
                table: "Valor",
                column: "IdAtributo",
                principalTable: "Atributo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
