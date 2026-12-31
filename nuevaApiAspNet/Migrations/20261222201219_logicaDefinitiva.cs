using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace nuevaApiAspNet.Migrations
{
    /// <inheritdoc />
    public partial class logicaDefinitiva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductoAtributo_Unidad_UnidadId",
                table: "ProductoAtributo");

            migrationBuilder.DropTable(
                name: "Unidad");

            migrationBuilder.DropIndex(
                name: "IX_ProductoAtributo_UnidadId",
                table: "ProductoAtributo");

            migrationBuilder.DropColumn(
                name: "UnidadId",
                table: "ProductoAtributo");

            migrationBuilder.DropColumn(
                name: "unidadId",
                table: "ProductoAtributo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UnidadId",
                table: "ProductoAtributo",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "unidadId",
                table: "ProductoAtributo",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Unidad",
                columns: table => new
                {
                    idCombinacion = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cantidad = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("idCombinacion", x => x.idCombinacion);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductoAtributo_UnidadId",
                table: "ProductoAtributo",
                column: "UnidadId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductoAtributo_Unidad_UnidadId",
                table: "ProductoAtributo",
                column: "UnidadId",
                principalTable: "Unidad",
                principalColumn: "idCombinacion",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
