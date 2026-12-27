namespace MiniPideYa.Domain.Entities;

/// <summary>
/// Línea individual de un pedido con snapshot de nombre y precio unitario.
/// </summary>
public class DetallePedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public string NombreProducto { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; private set; }

    public DetallePedido() { }

    public DetallePedido(Producto producto, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(producto);
        if (cantidad <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor a cero.");
        }

        ProductoId = producto.Id;
        NombreProducto = producto.Nombre;
        PrecioUnitario = producto.PrecioUnitario;
        Cantidad = cantidad;
        CalcularSubtotal();
    }

    public void CalcularSubtotal()
    {
        Subtotal = decimal.Round(PrecioUnitario * Cantidad, 2, MidpointRounding.AwayFromZero);
    }

    public void IncrementarCantidad(int cantidadAdicional)
    {
        if (cantidadAdicional <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidadAdicional), "La cantidad adicional debe ser mayor a cero.");
        }

        Cantidad += cantidadAdicional;
        CalcularSubtotal();
    }
}
