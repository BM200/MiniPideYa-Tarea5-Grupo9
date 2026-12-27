using MiniPideYa.Application.DTOs;
using MiniPideYa.Domain.Entities;

namespace MiniPideYa.Application.Services;

public interface IPedidoService
{
    Task<IReadOnlyList<Producto>> ObtenerCatalogoAsync(CancellationToken ct = default);
    Task<ResultadoOperacion<Pedido>> CrearPedidoAsync(CrearPedidoRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<Pedido>> ConsultarMisPedidosAsync(string? correo, string? codigoSeguimiento, CancellationToken ct = default);
    Task<Pedido?> ObtenerDetallePedidoAsync(int id, CancellationToken ct = default);
}
