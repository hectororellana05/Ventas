using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace nuevaApiAspNet.Migrations
{
    /// <inheritdoc />
    public partial class productos1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "detalle1",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "detalle2",
                table: "Productos");

            migrationBuilder.AlterColumn<decimal>(
                name: "precioUnitario",
                table: "Productos",
                type: "numeric(2)",
                precision: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "cantidad",
                table: "Productos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "imgUrl",
                table: "Productos",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cantidad",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "imgUrl",
                table: "Productos");

            migrationBuilder.AlterColumn<int>(
                name: "precioUnitario",
                table: "Productos",
                type: "integer",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(2)",
                oldPrecision: 2);

            migrationBuilder.AddColumn<string>(
                name: "detalle1",
                table: "Productos",
                type: "character varying(70)",
                maxLength: 70,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "detalle2",
                table: "Productos",
                type: "character varying(70)",
                maxLength: 70,
                nullable: false,
                defaultValue: "");
        }
    }
}
