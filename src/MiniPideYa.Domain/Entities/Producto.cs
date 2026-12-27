namespace MiniPideYa.Domain.Entities;

/// <summary>
/// Producto disponible en el catálogo para armar pedidos (HU-01).
/// </summary>
public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public bool Disponible { get; set; } = true;
    public string? ImagenUrl { get; set; }

    public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();
}
