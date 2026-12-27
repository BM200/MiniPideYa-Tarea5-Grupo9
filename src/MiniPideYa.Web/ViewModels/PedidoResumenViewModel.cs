using MiniPideYa.Domain.Enums;

namespace MiniPideYa.Web.ViewModels;

public class PedidoResumenViewModel
{
    public int Id { get; set; }
    public string CodigoSeguimiento { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string CorreoCliente { get; set; } = string.Empty;
    public DateTime FechaCreacionLocal { get; set; }
    public EstadoPedido Estado { get; set; }
    public int CantidadArticulos { get; set; }
    public decimal Total { get; set; }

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
}
