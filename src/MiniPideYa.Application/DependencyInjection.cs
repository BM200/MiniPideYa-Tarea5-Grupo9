using Microsoft.Extensions.DependencyInjection;
using MiniPideYa.Application.Services;

namespace MiniPideYa.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPedidoService, PedidoService>();
        return services;
    }
}
