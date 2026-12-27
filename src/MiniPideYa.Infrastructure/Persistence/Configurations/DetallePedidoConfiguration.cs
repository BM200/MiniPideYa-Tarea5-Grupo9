using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniPideYa.Domain.Entities;

namespace MiniPideYa.Infrastructure.Persistence.Configurations;

public class DetallePedidoConfiguration : IEntityTypeConfiguration<DetallePedido>
{
    public void Configure(EntityTypeBuilder<DetallePedido> builder)
    {
        builder.ToTable("DetallesPedido");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.NombreProducto)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(d => d.PrecioUnitario)
            .HasPrecision(10, 2);

        builder.Property(d => d.Cantidad)
            .IsRequired();

        builder.Property(d => d.Subtotal)
            .HasPrecision(10, 2);

        builder.HasOne(d => d.Producto)
            .WithMany(p => p.DetallesPedido)
            .HasForeignKey(d => d.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
