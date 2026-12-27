using Microsoft.EntityFrameworkCore;
using MiniPideYa.Domain.Entities;

namespace MiniPideYa.Infrastructure.Persistence;

public class MiniPideYaDbContext : DbContext
{
    public MiniPideYaDbContext(DbContextOptions<MiniPideYaDbContext> options) : base(options)
    {
    }

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MiniPideYaDbContext).Assembly);
    }
}
