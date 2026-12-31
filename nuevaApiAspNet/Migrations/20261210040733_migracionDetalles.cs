using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace nuevaApiAspNet.Migrations
{
    /// <inheritdoc />
    public partial class migracionDetalles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Detalles_Productos_Id",
                table: "Detalles");

            migrationBuilder.DropForeignKey(
                name: "FK_Detalles_Ventas_VentaId",
                table: "Detalles");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Categorias_Id",
                table: "Productos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Clientes_documento",
                table: "Ventas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Pagos_Id",
                table: "Ventas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ventas",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_Id",
                table: "Ventas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usuarios",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Productos",
                table: "Productos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Pagos",
                table: "Pagos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Detalles",
                table: "Detalles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clientes",
                table: "Clientes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categorias",
                table: "Categorias");

            migrationBuilder.RenameTable(
                name: "Categorias",
                newName: "Categoria");

            migrationBuilder.RenameColumn(
                name: "impuestoCalculado",
                table: "Ventas",
                newName: "impuestoTotal");

            migrationBuilder.RenameColumn(
                name: "fecha",
                table: "Ventas",
                newName: "fechaVenta");

            migrationBuilder.RenameColumn(
                name: "documento",
                table: "Ventas",
                newName: "cliente");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Ventas",
                newName: "pago");

            migrationBuilder.RenameIndex(
                name: "IX_Ventas_documento",
                table: "Ventas",
                newName: "IX_Ventas_cliente");

            migrationBuilder.RenameColumn(
                name: "Rol",
                table: "Usuarios",
                newName: "rol");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Usuarios",
                newName: "password");

            migrationBuilder.RenameColumn(
                name: "NombreUsuario",
                table: "Usuarios",
                newName: "nombre");

            migrationBuilder.RenameColumn(
                name: "VentaId",
                table: "Detalles",
                newName: "venta");

            migrationBuilder.RenameIndex(
                name: "IX_Detalles_VentaId",
                table: "Detalles",
                newName: "IX_Detalles_venta");

            migrationBuilder.RenameColumn(
                name: "subcategoria",
                table: "Categoria",
                newName: "subCategoria");

            migrationBuilder.AlterColumn<string>(
                name: "cliente",
                table: "Ventas",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdPago",
                table: "Ventas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "rol",
                table: "Usuarios",
                type: "character varying(35)",
                maxLength: 35,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "password",
                table: "Usuarios",
                type: "character varying(60)",
                maxLength: 60,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "Usuarios",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "Productos",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "detalle2",
                table: "Productos",
                type: "character varying(70)",
                maxLength: 70,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "detalle1",
                table: "Productos",
                type: "character varying(70)",
                maxLength: 70,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Productos",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<int>(
                name: "categoria",
                table: "Productos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "tipoPago",
                table: "Pagos",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "estado",
                table: "Pagos",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Detalles",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<int>(
                name: "producto",
                table: "Detalles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "tipoDocumento",
                table: "Clientes",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "sexo",
                table: "Clientes",
                type: "character varying(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "Clientes",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaNacimiento",
                table: "Clientes",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "correoElectronico",
                table: "Clientes",
                type: "character varying(75)",
                maxLength: 75,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "apellidos",
                table: "Clientes",
                type: "character varying(70)",
                maxLength: 70,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "subCategoria",
                table: "Categoria",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "Categoria",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                table: "Categoria",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "idVenta",
                table: "Ventas",
                column: "VentaId");

            migrationBuilder.AddPrimaryKey(
                name: "idUsuario",
                table: "Usuarios",
                column: "usuarioId");

            migrationBuilder.AddPrimaryKey(
                name: "idProducto",
                table: "Productos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "idPago",
                table: "Pagos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "id",
                table: "Detalles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "documento",
                table: "Clientes",
                column: "documento");

            migrationBuilder.AddPrimaryKey(
                name: "IdCategoria",
                table: "Categoria",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas",
                column: "IdPago");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_nombre",
                table: "Usuarios",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_categoria",
                table: "Productos",
                column: "categoria");

            migrationBuilder.CreateIndex(
                name: "IX_Detalles_producto",
                table: "Detalles",
                column: "producto");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_correoElectronico",
                table: "Clientes",
                column: "correoElectronico",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categoria_subCategoria",
                table: "Categoria",
                column: "subCategoria",
                unique: true);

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

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Clientes_cliente",
                table: "Ventas",
                column: "cliente",
                principalTable: "Clientes",
                principalColumn: "documento",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_Detalles_Productos_producto",
                table: "Detalles");

            migrationBuilder.DropForeignKey(
                name: "FK_Detalles_Ventas_venta",
                table: "Detalles");

            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Categoria_categoria",
                table: "Productos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Clientes_cliente",
                table: "Ventas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Pagos_IdPago",
                table: "Ventas");

            migrationBuilder.DropPrimaryKey(
                name: "idVenta",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_IdPago",
                table: "Ventas");

            migrationBuilder.DropPrimaryKey(
                name: "idUsuario",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_nombre",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "idProducto",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_categoria",
                table: "Productos");

            migrationBuilder.DropPrimaryKey(
                name: "idPago",
                table: "Pagos");

            migrationBuilder.DropPrimaryKey(
                name: "id",
                table: "Detalles");

            migrationBuilder.DropIndex(
                name: "IX_Detalles_producto",
                table: "Detalles");

            migrationBuilder.DropPrimaryKey(
                name: "documento",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_correoElectronico",
                table: "Clientes");

            migrationBuilder.DropPrimaryKey(
                name: "IdCategoria",
                table: "Categoria");

            migrationBuilder.DropIndex(
                name: "IX_Categoria_subCategoria",
                table: "Categoria");

            migrationBuilder.DropColumn(
                name: "IdPago",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "categoria",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "producto",
                table: "Detalles");

            migrationBuilder.RenameTable(
                name: "Categoria",
                newName: "Categorias");

            migrationBuilder.RenameColumn(
                name: "impuestoTotal",
                table: "Ventas",
                newName: "impuestoCalculado");

            migrationBuilder.RenameColumn(
                name: "fechaVenta",
                table: "Ventas",
                newName: "fecha");

            migrationBuilder.RenameColumn(
                name: "cliente",
                table: "Ventas",
                newName: "documento");

            migrationBuilder.RenameColumn(
                name: "pago",
                table: "Ventas",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Ventas_cliente",
                table: "Ventas",
                newName: "IX_Ventas_documento");

            migrationBuilder.RenameColumn(
                name: "rol",
                table: "Usuarios",
                newName: "Rol");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "Usuarios",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "nombre",
                table: "Usuarios",
                newName: "NombreUsuario");

            migrationBuilder.RenameColumn(
                name: "venta",
                table: "Detalles",
                newName: "VentaId");

            migrationBuilder.RenameIndex(
                name: "IX_Detalles_venta",
                table: "Detalles",
                newName: "IX_Detalles_VentaId");

            migrationBuilder.RenameColumn(
                name: "subCategoria",
                table: "Categorias",
                newName: "subcategoria");

            migrationBuilder.AlterColumn<string>(
                name: "documento",
                table: "Ventas",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Rol",
                table: "Usuarios",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(35)",
                oldMaxLength: 35);

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Usuarios",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(60)",
                oldMaxLength: 60);

            migrationBuilder.AlterColumn<string>(
                name: "NombreUsuario",
                table: "Usuarios",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "Productos",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "detalle2",
                table: "Productos",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(70)",
                oldMaxLength: 70);

            migrationBuilder.AlterColumn<string>(
                name: "detalle1",
                table: "Productos",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(70)",
                oldMaxLength: 70);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Productos",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<string>(
                name: "tipoPago",
                table: "Pagos",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "estado",
                table: "Pagos",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Detalles",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<string>(
                name: "tipoDocumento",
                table: "Clientes",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "sexo",
                table: "Clientes",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "Clientes",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "fechaNacimiento",
                table: "Clientes",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "correoElectronico",
                table: "Clientes",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(75)",
                oldMaxLength: 75);

            migrationBuilder.AlterColumn<string>(
                name: "apellidos",
                table: "Clientes",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(70)",
                oldMaxLength: 70);

            migrationBuilder.AlterColumn<string>(
                name: "subcategoria",
                table: "Categorias",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                table: "Categorias",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                table: "Categorias",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ventas",
                table: "Ventas",
                column: "VentaId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usuarios",
                table: "Usuarios",
                column: "usuarioId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Productos",
                table: "Productos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pagos",
                table: "Pagos",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Detalles",
                table: "Detalles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clientes",
                table: "Clientes",
                column: "documento");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categorias",
                table: "Categorias",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_Id",
                table: "Ventas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Detalles_Productos_Id",
                table: "Detalles",
                column: "Id",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Detalles_Ventas_VentaId",
                table: "Detalles",
                column: "VentaId",
                principalTable: "Ventas",
                principalColumn: "VentaId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Categorias_Id",
                table: "Productos",
                column: "Id",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Clientes_documento",
                table: "Ventas",
                column: "documento",
                principalTable: "Clientes",
                principalColumn: "documento");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Pagos_Id",
                table: "Ventas",
                column: "Id",
                principalTable: "Pagos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
