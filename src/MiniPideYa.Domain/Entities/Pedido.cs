using MiniPideYa.Domain.Enums;

namespace MiniPideYa.Domain.Entities;

/// <summary>
/// Agregado raíz que representa un pedido realizado por un cliente (HU-01 y HU-05).
/// </summary>
public class Pedido
{
    public int Id { get; set; }
    public string CodigoSeguimiento { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string CorreoCliente { get; set; } = string.Empty;
    public string TelefonoCliente { get; set; } = string.Empty;
    public string DireccionEntrega { get; set; } = string.Empty;
    public string? Notas { get; set; }
    public DateTime FechaCreacionUtc { get; set; } = DateTime.UtcNow;
    public EstadoPedido Estado { get; set; } = EstadoPedido.Recibido;
    public decimal Total { get; private set; }

    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();

    public Pedido()
    {
        CodigoSeguimiento = GenerarCodigoSeguimiento();
    }

    public void AgregarDetalle(Producto producto, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(producto);
        if (!producto.Disponible)
        {
            throw new InvalidOperationException($"El producto '{producto.Nombre}' no está disponible.");
        }

        var existente = Detalles.FirstOrDefault(d => d.ProductoId == producto.Id);
        if (existente is not null)
        {
            existente.IncrementarCantidad(cantidad);
        }
        else
        {
            Detalles.Add(new DetallePedido(producto, cantidad));
        }

        RecalcularTotal();
    }

    public void RecalcularTotal()
    {
        foreach (var detalle in Detalles)
        {
            detalle.CalcularSubtotal();
        }

        Total = decimal.Round(Detalles.Sum(d => d.Subtotal), 2, MidpointRounding.AwayFromZero);
    }

    public static string GenerarCodigoSeguimiento()
    {
        var fecha = DateTime.UtcNow.ToString("yyyyMMdd");
        var sufijo = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        return $"PY-{fecha}-{sufijo}";
    }
}
