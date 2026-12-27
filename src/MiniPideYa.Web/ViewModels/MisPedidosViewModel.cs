using System.ComponentModel.DataAnnotations;

namespace MiniPideYa.Web.ViewModels;

/// <summary>
/// ViewModel de consulta y listado para la vista Mis Pedidos (HU-05).
/// </summary>
public class MisPedidosViewModel
{
    [EmailAddress(ErrorMessage = "El correo ingresado no tiene un formato válido.")]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }

    [StringLength(32, ErrorMessage = "El código de seguimiento no puede exceder 32 caracteres.")]
    [Display(Name = "Código de seguimiento")]
    public string? CodigoSeguimiento { get; set; }

    public bool BusquedaRealizada { get; set; }

    public IReadOnlyList<PedidoResumenViewModel> Pedidos { get; set; } = Array.Empty<PedidoResumenViewModel>();
}
