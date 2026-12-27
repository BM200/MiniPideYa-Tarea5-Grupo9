namespace MiniPideYa.Domain.Enums;

/// <summary>
/// Ciclo de vida de un pedido en Mini PideYa.
/// </summary>
public enum EstadoPedido
{
    Recibido = 1,
    EnPreparacion = 2,
    EnCamino = 3,
    Entregado = 4,
    Cancelado = 5
}
