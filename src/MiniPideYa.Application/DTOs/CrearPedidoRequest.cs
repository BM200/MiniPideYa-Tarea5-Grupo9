namespace MiniPideYa.Application.DTOs;

public sealed record CrearPedidoRequest(
    string NombreCliente,
    string CorreoCliente,
    string TelefonoCliente,
    string DireccionEntrega,
    string? Notas,
    IReadOnlyList<ItemPedidoRequest> Items
);
