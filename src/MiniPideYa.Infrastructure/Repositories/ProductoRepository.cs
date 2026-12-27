using Microsoft.EntityFrameworkCore;
using MiniPideYa.Application.Interfaces;
using MiniPideYa.Domain.Entities;
using MiniPideYa.Infrastructure.Persistence;

namespace MiniPideYa.Infrastructure.Repositories;

public sealed class ProductoRepository : IProductoRepository
{
    private readonly MiniPideYaDbContext _context;

    public ProductoRepository(MiniPideYaDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Producto>> ObtenerDisponiblesAsync(CancellationToken ct = default)
    {
        return await _context.Productos
            .AsNoTracking()
            .Where(p => p.Disponible)
            .OrderBy(p => p.Categoria)
            .ThenBy(p => p.Nombre)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Producto>> ObtenerPorIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var listaIds = ids.Distinct().ToList();
        if (listaIds.Count == 0)
        {
            return Array.Empty<Producto>();
        }

        return await _context.Productos
            .AsNoTracking()
            .Where(p => listaIds.Contains(p.Id))
            .ToListAsync(ct);
    }
}
