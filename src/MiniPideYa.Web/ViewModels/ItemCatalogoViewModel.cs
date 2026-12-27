using System.ComponentModel.DataAnnotations;

namespace MiniPideYa.Web.ViewModels;

public class ItemCatalogoViewModel
{
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }

    [Range(0, 50, ErrorMessage = "La cantidad debe estar entre 0 y 50 unidades.")]
    public int Cantidad { get; set; }
}
