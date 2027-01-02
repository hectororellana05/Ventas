using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace nuevaApiAspNet.models
{
    public class GeneralContext : DbContext
    {
        private readonly IConfiguration _config;
        public GeneralContext(DbContextOptions<GeneralContext> options) : base(options) { }

        public virtual DbSet<Categoria> Categorias { get; set; }
        public virtual DbSet<Cliente> Clientes { get; set; }
        public virtual DbSet<detalleVenta> Detalles { get; set; }
        public virtual DbSet<Pago> Pagos { get; set; }
        public virtual DbSet<Producto> Productos { get; set; }
        public virtual DbSet<usuario> Usuarios { get; set; }    
        public virtual DbSet<Venta> Ventas { get; set; }
        public virtual DbSet<Atributo> Atributos { get; set; }
        public virtual DbSet<Valor> Valores { get; set; }
        public virtual DbSet<ProductoAtributo> ProductoAtributos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(c  => c.Id).HasName("IdCategoria");
                entity.ToTable("Categorias");
                entity.Property(c => c.nombre).HasMaxLength(50).HasColumnName("nombre").IsRequired(true);
                entity.Property(c => c.descripcion).HasMaxLength(50).HasColumnName("descripcion").IsRequired(false);
                entity.Property(c => c.subcategoria).HasMaxLength(50).HasColumnName("subCategoria").IsRequired(true);
                entity.HasIndex(c => c.subcategoria).IsUnique();
            });
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(c => c.documento).HasName("documento");
                entity.ToTable("Clientes");
                entity.Property(c => c.nombre).HasMaxLength(50).HasColumnName("nombre").IsRequired(true);
                entity.Property(c => c.sexo).HasMaxLength(15).HasColumnName("sexo").IsRequired(true);
                entity.Property(c => c.apellidos).HasMaxLength(70).HasColumnName("apellidos").IsRequired(true);
                entity.Property(c => c.correoElectronico).HasMaxLength(75).HasColumnName("correoElectronico").IsRequired(true);
                entity.HasIndex(c => c.correoElectronico).IsUnique(true);
                entity.Property(c => c.tipoDocumento).HasMaxLength(50).HasColumnName("tipoDocumento").IsRequired(true);
                entity.Property(c => c.fechaNacimiento).IsRequired(false).HasColumnName("fechaNacimiento");
            });
            modelBuilder.Entity<detalleVenta>(entity =>
            {
                entity.HasKey(c => c.Id).HasName("id");
                entity.ToTable("detalleVentas");
                entity.Property(c => c.cantidad).HasColumnName("cantidad").IsRequired(true);
                entity.Property(c => c.productoId).HasColumnName("producto").IsRequired(true);
                entity.Property(c => c.VentaId).HasColumnName("venta").IsRequired(true);
            });
            modelBuilder.Entity<Pago>(entity =>
            {
                entity.HasKey(c => c.Id).HasName("idPago");
                entity.ToTable("Pagos");
                entity.Property(c => c.tipoPago).HasMaxLength(50).HasColumnName("tipoPago").IsRequired(true);
                entity.Property(c => c.estado).HasMaxLength(50).HasColumnName("estado").IsRequired(true);
                entity.Property(c => c.fechaProgramada).HasColumnName("fechaProgramada").IsRequired(true);
            });
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.HasKey(c => c.Id).HasName("idProducto");
                entity.ToTable("Productos");
                entity.Property(c => c.nombre).HasColumnName("nombre").HasMaxLength(50).IsRequired(true);
                entity.Property(c => c.precioUnitario).HasPrecision(10,2).HasColumnName("precioUnitario").IsRequired(true);
                entity.Property(c => c.categoriaId).HasColumnName("categoria").IsRequired(true);
                entity.Property(c => c.cantidad).HasColumnName("cantidad").IsRequired(true);
                entity.Property(c => c.imgUrl).HasColumnName("imgUrl").IsRequired(true);
            });
            modelBuilder.Entity<usuario>(entity =>
            {
                entity.HasKey(c => c.usuarioId).HasName("idUsuario");
                entity.ToTable("Usuarios");
                entity.Property(c => c.NombreUsuario).HasMaxLength(30).HasColumnName("nombre").IsRequired(true);
                entity.HasIndex(c => c.NombreUsuario).IsUnique(true);
                entity.Property(c => c.Rol).HasColumnName("rol").HasMaxLength(35).IsRequired(true);
                entity.Property(c => c.PasswordHash).HasColumnName("password").HasMaxLength(60).IsRequired(true);
            });
            modelBuilder.Entity<Venta>(entity =>
            {
                entity.HasKey(c => c.VentaId).HasName("idVenta");
                entity.ToTable("Ventas");
                entity.Property(c => c.fecha).HasColumnName("fechaVenta").IsRequired(true);
                entity.Property(c => c.documento).HasColumnName("cliente").IsRequired(true);
                entity.Property(c => c.total).HasColumnName("total").HasPrecision(2).IsRequired(true);
                entity.Property(c => c.impuestoCalculado).HasColumnName("impuestoTotal").HasPrecision(2).IsRequired(true);
            });
            modelBuilder.Entity<Atributo>(entity =>
            {
                entity.HasKey(c => c.Id).HasName("idAtributo");
                entity.ToTable("Atributo");
                entity.Property(x => x.nombre).HasColumnName("nombre").HasMaxLength(40).IsRequired(true);
                entity.HasIndex(x => x.nombre).IsUnique(true);
                entity.Property(x => x.tipoDato).HasColumnName("tipoDato").HasMaxLength(40).IsRequired(true);
            });
            modelBuilder.Entity<Valor>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("idValor");
                entity.ToTable("Valor");
                entity.Property(e => e.valorAtributo).HasMaxLength(60).IsRequired(true).HasColumnName("valorAtributo");
            });
            modelBuilder.Entity<ProductoAtributo>(entity =>
            {
                entity.HasKey(c => c.Id).HasName("idProductoAtributo");
                entity.ToTable("ProductoAtributo");
                entity.Property(e => e.idProducto).IsRequired(true).HasColumnName("idProducto");
                entity.Property(e => e.idValor).IsRequired(true).HasColumnName("idValor");
                entity.HasIndex(e => new { e.idValor, e.idProducto }).IsUnique(true);
            });
        }
    }
}
