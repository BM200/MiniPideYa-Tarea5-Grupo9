using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniPideYa.Application.Interfaces;
using MiniPideYa.Infrastructure.Persistence;
using MiniPideYa.Infrastructure.Repositories;

namespace MiniPideYa.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=Data/minipideya.db";

        services.AddDbContext<MiniPideYaDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<IPedidoRepository, PedidoRepository>();

        return services;
    }
}
