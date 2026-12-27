using Microsoft.EntityFrameworkCore;
using MiniPideYa.Application.Interfaces;
using MiniPideYa.Domain.Entities;
using MiniPideYa.Infrastructure.Persistence;

namespace MiniPideYa.Infrastructure.Repositories;

public sealed class PedidoRepository : IPedidoRepository
{
    private readonly MiniPideYaDbContext _context;

    public PedidoRepository(MiniPideYaDbContext context)
    {
        _context = context;
    }

    public async Task<Pedido> AgregarAsync(Pedido pedido, CancellationToken ct = default)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync(ct);
        return pedido;
    }

    public async Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<Pedido?> ObtenerPorCodigoAsync(string codigoSeguimiento, CancellationToken ct = default)
    {
        var codigo = codigoSeguimiento.Trim().ToUpperInvariant();
        return await _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.CodigoSeguimiento == codigo, ct);
    }

    public async Task<IReadOnlyList<Pedido>> ObtenerPorClienteAsync(
        string? correo,
        string? codigoSeguimiento,
        CancellationToken ct = default)
    {
        var query = _context.Pedidos
            .AsNoTracking()
            .Include(p => p.Detalles)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(correo))
        {
            var correoNormalizado = correo.Trim().ToLowerInvariant();
            query = query.Where(p => p.CorreoCliente.ToLower() == correoNormalizado);
        }

        if (!string.IsNullOrWhiteSpace(codigoSeguimiento))
        {
            var codigoNormalizado = codigoSeguimiento.Trim().ToUpperInvariant();
            query = query.Where(p => p.CodigoSeguimiento == codigoNormalizado);
        }

        return await query
            .OrderByDescending(p => p.FechaCreacionUtc)
            .ToListAsync(ct);
    }
}
