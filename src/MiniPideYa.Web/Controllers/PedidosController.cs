using Microsoft.AspNetCore.Mvc;
using MiniPideYa.Application.DTOs;
using MiniPideYa.Application.Services;
using MiniPideYa.Domain.Entities;
using MiniPideYa.Web.ViewModels;

namespace MiniPideYa.Web.Controllers;

/// <summary>
/// Controlador MVC que implementa HU-01 (armar pedido con validación y PRG)
/// y HU-05 (consulta de mis pedidos y detalle).
/// </summary>
public class PedidosController : Controller
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    // HU-01: GET formulario de armado de pedido
    [HttpGet]
    public async Task<IActionResult> Crear(CancellationToken ct)
    {
        var model = new CrearPedidoViewModel();
        await HidratarCatalogoAsync(model, ct);
        return View(model);
    }

    // HU-01: POST con validación de servidor + patrón PRG (Post-Redirect-Get)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearPedidoViewModel model, CancellationToken ct)
    {
        if (model.Items is null || !model.Items.Any(i => i.Cantidad > 0))
        {
            const string mensajeItems = "Debes seleccionar al menos un producto con cantidad mayor a cero.";
            var yaRegistrado = ModelState.Values
                .SelectMany(v => v.Errors)
                .Any(e => e.ErrorMessage == mensajeItems);
            if (!yaRegistrado)
            {
                ModelState.AddModelError(nameof(model.Items), mensajeItems);
            }
        }

        if (!ModelState.IsValid)
        {
            await HidratarCatalogoAsync(model, ct);
            return View(model);
        }

        var request = new CrearPedidoRequest(
            model.NombreCliente,
            model.CorreoCliente,
            model.TelefonoCliente,
            model.DireccionEntrega,
            model.Notas,
            (model.Items ?? [])
                .Select(i => new ItemPedidoRequest(i.ProductoId, i.Cantidad))
                .ToList()
        );

        var resultado = await _pedidoService.CrearPedidoAsync(request, ct);
        if (!resultado.Exitoso || resultado.Datos is null)
        {
            foreach (var error in resultado.Errores)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            await HidratarCatalogoAsync(model, ct);
            return View(model);
        }

        TempData["PedidoCreado"] = $"¡Pedido {resultado.Datos.CodigoSeguimiento} confirmado con éxito!";
        TempData["CorreoUltimoPedido"] = resultado.Datos.CorreoCliente;

        // Patrón PRG: 302 Redirect hacia acción GET para evitar reenvíos al refrescar (F5).
        return RedirectToAction(nameof(Confirmacion), new { id = resultado.Datos.Id });
    }

    // HU-01: GET pantalla de confirmación (destino del PRG)
    [HttpGet]
    public async Task<IActionResult> Confirmacion(int id, CancellationToken ct)
    {
        var pedido = await _pedidoService.ObtenerDetallePedidoAsync(id, ct);
        if (pedido is null)
        {
            return NotFound();
        }

        return View(MapearDetalle(pedido));
    }

    // HU-05: GET listado y búsqueda de mis pedidos
    [HttpGet]
    public async Task<IActionResult> MisPedidos(string? correo, string? codigoSeguimiento, CancellationToken ct)
    {
        var model = new MisPedidosViewModel
        {
            Correo = correo?.Trim(),
            CodigoSeguimiento = codigoSeguimiento?.Trim(),
            BusquedaRealizada = !string.IsNullOrWhiteSpace(correo) || !string.IsNullOrWhiteSpace(codigoSeguimiento)
        };

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var pedidos = await _pedidoService.ConsultarMisPedidosAsync(correo, codigoSeguimiento, ct);
        model.Pedidos = pedidos.Select(p => new PedidoResumenViewModel
        {
            Id = p.Id,
            CodigoSeguimiento = p.CodigoSeguimiento,
            NombreCliente = p.NombreCliente,
            CorreoCliente = p.CorreoCliente,
            FechaCreacionLocal = ConvertirHoraLocal(p.FechaCreacionUtc),
            Estado = p.Estado,
            CantidadArticulos = p.Detalles.Sum(d => d.Cantidad),
            Total = p.Total
        }).ToList();

        return View(model);
    }

    // HU-05: GET detalle completo de un pedido
    [HttpGet]
    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var pedido = await _pedidoService.ObtenerDetallePedidoAsync(id, ct);
        if (pedido is null)
        {
            return NotFound();
        }

        return View(MapearDetalle(pedido));
    }

    private async Task HidratarCatalogoAsync(CrearPedidoViewModel model, CancellationToken ct)
    {
        var catalogo = await _pedidoService.ObtenerCatalogoAsync(ct);
        var cantidadesPrevias = model.Items
            .GroupBy(i => i.ProductoId)
            .ToDictionary(g => g.Key, g => g.First().Cantidad);

        model.Items = catalogo.Select(p => new ItemCatalogoViewModel
        {
            ProductoId = p.Id,
            Nombre = p.Nombre,
            Descripcion = p.Descripcion,
            Categoria = p.Categoria,
            PrecioUnitario = p.PrecioUnitario,
            Cantidad = cantidadesPrevias.GetValueOrDefault(p.Id, 0)
        }).ToList();
    }

    private static PedidoDetalleViewModel MapearDetalle(Pedido pedido)
    {
        return new PedidoDetalleViewModel
        {
            Id = pedido.Id,
            CodigoSeguimiento = pedido.CodigoSeguimiento,
            NombreCliente = pedido.NombreCliente,
            CorreoCliente = pedido.CorreoCliente,
            TelefonoCliente = pedido.TelefonoCliente,
            DireccionEntrega = pedido.DireccionEntrega,
            Notas = pedido.Notas,
            FechaCreacionLocal = ConvertirHoraLocal(pedido.FechaCreacionUtc),
            Estado = pedido.Estado,
            Total = pedido.Total,
            Lineas = pedido.Detalles
                .OrderBy(d => d.NombreProducto)
                .Select(d => new LineaPedidoDetalleViewModel
                {
                    NombreProducto = d.NombreProducto,
                    PrecioUnitario = d.PrecioUnitario,
                    Cantidad = d.Cantidad,
                    Subtotal = d.Subtotal
                })
                .ToList()
        };
    }

    private static DateTime ConvertirHoraLocal(DateTime utc)
    {
        var fechaUtc = DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        return fechaUtc.ToLocalTime();
    }
}
