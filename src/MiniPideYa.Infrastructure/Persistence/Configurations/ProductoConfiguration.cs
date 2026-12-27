using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniPideYa.Domain.Entities;

namespace MiniPideYa.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(p => p.Descripcion)
            .IsRequired()
            .HasMaxLength(350);

        builder.Property(p => p.Categoria)
            .IsRequired()
            .HasMaxLength(60);

        builder.Property(p => p.PrecioUnitario)
            .HasPrecision(10, 2);

        builder.Property(p => p.Disponible)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(p => p.ImagenUrl)
            .HasMaxLength(300);

        builder.HasIndex(p => new { p.Categoria, p.Disponible });
    }
}
