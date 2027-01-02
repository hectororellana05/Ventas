using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace nuevaApiAspNet.Migrations
{
    /// <inheritdoc />
    public partial class migracionDato : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "tipoDato",
                table: "Atributo",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "tipoDato",
                table: "Atributo");
        }
    }
}
