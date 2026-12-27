using MiniPideYa.Domain.Entities;

namespace MiniPideYa.Application.Interfaces;

public interface IPedidoRepository
{
    Task<Pedido> AgregarAsync(Pedido pedido, CancellationToken ct = default);
    Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<Pedido?> ObtenerPorCodigoAsync(string codigoSeguimiento, CancellationToken ct = default);
    Task<IReadOnlyList<Pedido>> ObtenerPorClienteAsync(string? correo, string? codigoSeguimiento, CancellationToken ct = default);
}
