using MiniPideYa.Application.DTOs;
using MiniPideYa.Application.Interfaces;
using MiniPideYa.Domain.Entities;
using MiniPideYa.Domain.Enums;

namespace MiniPideYa.Application.Services;

/// <summary>
/// Caso de uso principal de pedidos: armar pedido (HU-01) y consultar mis pedidos (HU-05).
/// </summary>
public sealed class PedidoService : IPedidoService
{
    private const int CantidadMaximaPorProducto = 50;

    private readonly IProductoRepository _productoRepository;
    private readonly IPedidoRepository _pedidoRepository;

    public PedidoService(IProductoRepository productoRepository, IPedidoRepository pedidoRepository)
    {
        _productoRepository = productoRepository;
        _pedidoRepository = pedidoRepository;
    }

    public Task<IReadOnlyList<Producto>> ObtenerCatalogoAsync(CancellationToken ct = default)
        => _productoRepository.ObtenerDisponiblesAsync(ct);

    public async Task<ResultadoOperacion<Pedido>> CrearPedidoAsync(
        CrearPedidoRequest request,
        CancellationToken ct = default)
    {
        var errores = new List<string>();

        if (string.IsNullOrWhiteSpace(request.NombreCliente))
            errores.Add("El nombre del cliente es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.CorreoCliente))
            errores.Add("El correo electrónico es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.TelefonoCliente))
            errores.Add("El teléfono de contacto es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.DireccionEntrega))
            errores.Add("La dirección de entrega es obligatoria.");

        var itemsSeleccionados = request.Items
            .Where(i => i.Cantidad > 0)
            .GroupBy(i => i.ProductoId)
            .Select(g => new ItemPedidoRequest(g.Key, g.Sum(x => x.Cantidad)))
            .ToList();

        if (itemsSeleccionados.Count == 0)
            errores.Add("Debes seleccionar al menos un producto con cantidad mayor a cero.");

        if (itemsSeleccionados.Any(i => i.Cantidad > CantidadMaximaPorProducto))
            errores.Add($"La cantidad máxima por producto es {CantidadMaximaPorProducto} unidades.");

        if (errores.Count > 0)
            return ResultadoOperacion<Pedido>.Fallo(errores);

        var idsSolicitados = itemsSeleccionados.Select(i => i.ProductoId).ToList();
        var productos = await _productoRepository.ObtenerPorIdsAsync(idsSolicitados, ct);
        var productosPorId = productos.ToDictionary(p => p.Id);

        foreach (var item in itemsSeleccionados)
        {
            if (!productosPorId.TryGetValue(item.ProductoId, out var producto))
            {
                errores.Add($"El producto con identificador {item.ProductoId} no existe.");
                continue;
            }

            if (!producto.Disponible)
            {
                errores.Add($"El producto '{producto.Nombre}' ya no está disponible.");
            }
        }

        if (errores.Count > 0)
            return ResultadoOperacion<Pedido>.Fallo(errores);

        var pedido = new Pedido
        {
            NombreCliente = request.NombreCliente.Trim(),
            CorreoCliente = request.CorreoCliente.Trim().ToLowerInvariant(),
            TelefonoCliente = request.TelefonoCliente.Trim(),
            DireccionEntrega = request.DireccionEntrega.Trim(),
            Notas = string.IsNullOrWhiteSpace(request.Notas) ? null : request.Notas.Trim(),
            FechaCreacionUtc = DateTime.UtcNow,
            Estado = EstadoPedido.Recibido
        };

        // Los precios y subtotales se calculan exclusivamente en el servidor.
        foreach (var item in itemsSeleccionados)
        {
            pedido.AgregarDetalle(productosPorId[item.ProductoId], item.Cantidad);
        }

        var guardado = await _pedidoRepository.AgregarAsync(pedido, ct);
        return ResultadoOperacion<Pedido>.Ok(guardado);
    }

    public Task<IReadOnlyList<Pedido>> ConsultarMisPedidosAsync(
        string? correo,
        string? codigoSeguimiento,
        CancellationToken ct = default)
    {
        var correoLimpio = string.IsNullOrWhiteSpace(correo) ? null : correo.Trim().ToLowerInvariant();
        var codigoLimpio = string.IsNullOrWhiteSpace(codigoSeguimiento) ? null : codigoSeguimiento.Trim().ToUpperInvariant();
        return _pedidoRepository.ObtenerPorClienteAsync(correoLimpio, codigoLimpio, ct);
    }

    public Task<Pedido?> ObtenerDetallePedidoAsync(int id, CancellationToken ct = default)
        => _pedidoRepository.ObtenerPorIdAsync(id, ct);
}
