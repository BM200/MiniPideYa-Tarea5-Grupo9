using MiniPideYa.Domain.Enums;

namespace MiniPideYa.Web.ViewModels;

public class LineaPedidoDetalleViewModel
{
    public string NombreProducto { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
}

public class PedidoDetalleViewModel
{
    public int Id { get; set; }
    public string CodigoSeguimiento { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string CorreoCliente { get; set; } = string.Empty;
    public string TelefonoCliente { get; set; } = string.Empty;
    public string DireccionEntrega { get; set; } = string.Empty;
    public string? Notas { get; set; }
    public DateTime FechaCreacionLocal { get; set; }
    public EstadoPedido Estado { get; set; }
    public decimal Total { get; set; }
    public IReadOnlyList<LineaPedidoDetalleViewModel> Lineas { get; set; } = Array.Empty<LineaPedidoDetalleViewModel>();

    public string EstadoTexto => Estado switch
    {
        EstadoPedido.Recibido => "Recibido",
        EstadoPedido.EnPreparacion => "En preparación",
        EstadoPedido.EnCamino => "En camino",
        EstadoPedido.Entregado => "Entregado",
        EstadoPedido.Cancelado => "Cancelado",
        _ => Estado.ToString()
    };

    public string EstadoBadgeClass => Estado switch
    {
        EstadoPedido.Recibido => "badge-estado-recibido",
        EstadoPedido.EnPreparacion => "badge-estado-preparacion",
        EstadoPedido.EnCamino => "badge-estado-camino",
        EstadoPedido.Entregado => "badge-estado-entregado",
        EstadoPedido.Cancelado => "badge-estado-cancelado",
        _ => "bg-secondary"
    };

    public int PasoActual => Estado switch
    {
        EstadoPedido.Recibido => 1,
        EstadoPedido.EnPreparacion => 2,
        EstadoPedido.EnCamino => 3,
        EstadoPedido.Entregado => 4,
        _ => 0
    };
}
