using System.ComponentModel.DataAnnotations;

namespace MiniPideYa.Web.ViewModels;

/// <summary>
/// ViewModel del formulario validado para armar un pedido (HU-01).
/// </summary>
public class CrearPedidoViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Ingresa tu nombre completo.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 120 caracteres.")]
    [Display(Name = "Nombre completo")]
    public string NombreCliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa tu correo electrónico.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    [StringLength(160, ErrorMessage = "El correo no puede exceder 160 caracteres.")]
    [Display(Name = "Correo electrónico")]
    public string CorreoCliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa tu número de teléfono.")]
    [Phone(ErrorMessage = "Ingresa un número de teléfono válido.")]
    [StringLength(25, MinimumLength = 8, ErrorMessage = "El teléfono debe tener entre 8 y 25 caracteres.")]
    [Display(Name = "Teléfono")]
    public string TelefonoCliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa la dirección de entrega.")]
    [StringLength(280, MinimumLength = 8, ErrorMessage = "La dirección debe tener al menos 8 caracteres.")]
    [Display(Name = "Dirección de entrega")]
    public string DireccionEntrega { get; set; } = string.Empty;

    [StringLength(400, ErrorMessage = "Las notas no pueden exceder 400 caracteres.")]
    [Display(Name = "Notas o instrucciones (opcional)")]
    public string? Notas { get; set; }

    public List<ItemCatalogoViewModel> Items { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Items is null || !Items.Any(i => i.Cantidad > 0))
        {
            yield return new ValidationResult(
                "Debes seleccionar al menos un producto con cantidad mayor a cero.",
                new[] { nameof(Items) });
        }
    }
}
