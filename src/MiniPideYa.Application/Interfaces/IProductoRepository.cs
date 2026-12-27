using MiniPideYa.Domain.Entities;

namespace MiniPideYa.Application.Interfaces;

public interface IProductoRepository
{
    Task<IReadOnlyList<Producto>> ObtenerDisponiblesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Producto>> ObtenerPorIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
}
