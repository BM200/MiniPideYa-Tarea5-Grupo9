using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiniPideYa.Domain.Entities;

namespace MiniPideYa.Infrastructure.Persistence.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.CodigoSeguimiento)
            .IsRequired()
            .HasMaxLength(32);

        builder.HasIndex(p => p.CodigoSeguimiento)
            .IsUnique();

        builder.Property(p => p.NombreCliente)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(p => p.CorreoCliente)
            .IsRequired()
            .HasMaxLength(160);

        builder.HasIndex(p => p.CorreoCliente);

        builder.Property(p => p.TelefonoCliente)
            .IsRequired()
            .HasMaxLength(25);

        builder.Property(p => p.DireccionEntrega)
            .IsRequired()
            .HasMaxLength(280);

        builder.Property(p => p.Notas)
            .HasMaxLength(400);

        builder.Property(p => p.FechaCreacionUtc)
            .IsRequired();

        builder.Property(p => p.Estado)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(25);

        builder.Property(p => p.Total)
            .HasPrecision(10, 2);

        builder.HasMany(p => p.Detalles)
            .WithOne(d => d.Pedido)
            .HasForeignKey(d => d.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
