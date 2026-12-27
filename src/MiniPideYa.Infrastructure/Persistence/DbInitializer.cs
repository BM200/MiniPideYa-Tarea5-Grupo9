using Microsoft.EntityFrameworkCore;
using MiniPideYa.Domain.Entities;
using MiniPideYa.Domain.Enums;

namespace MiniPideYa.Infrastructure.Persistence;

/// <summary>
/// Aplica migraciones pendientes y carga datos semilla de forma idempotente.
/// </summary>
public static class DbInitializer
{
    public static async Task InicializarAsync(MiniPideYaDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Productos.AnyAsync())
        {
            var productos = new List<Producto>
            {
                new()
                {
                    Nombre = "Hamburguesa Clásica",
                    Descripcion = "Carne 100% res a la parrilla, queso cheddar, lechuga, tomate y salsa especial en pan brioche.",
                    Categoria = "Hamburguesas",
                    PrecioUnitario = 45.00m,
                    Disponible = true
                },
                new()
                {
                    Nombre = "Hamburguesa Doble Tocino",
                    Descripcion = "Doble torta de res, tocino crujiente, queso suizo y cebolla caramelizada.",
                    Categoria = "Hamburguesas",
                    PrecioUnitario = 62.00m,
                    Disponible = true
                },
                new()
                {
                    Nombre = "Tacos al Pastor (3 uds)",
                    Descripcion = "Tres tacos en tortilla de maíz con carne marinada, piña asada, cilantro y cebolla.",
                    Categoria = "Antojitos",
                    PrecioUnitario = 32.00m,
                    Disponible = true
                },
                new()
                {
                    Nombre = "Shuco Mixto USAC",
                    Descripcion = "Pan tostado con guacamole, repollo, salchicha, longaniza, carne asada y aderezos.",
                    Categoria = "Antojitos",
                    PrecioUnitario = 28.00m,
                    Disponible = true
                },
                new()
                {
                    Nombre = "Pizza Personal Pepperoni",
                    Descripcion = "Masa artesanal al horno, salsa de tomate de la casa, mozzarella y pepperoni.",
                    Categoria = "Pizzas",
                    PrecioUnitario = 48.00m,
                    Disponible = true
                },
                new()
                {
                    Nombre = "Papas Fritas con Queso",
                    Descripcion = "Porción grande de papas crujientes bañadas en salsa de queso cheddar y jalapeños.",
                    Categoria = "Acompañamientos",
                    PrecioUnitario = 24.00m,
                    Disponible = true
                },
                new()
                {
                    Nombre = "Limonada con Hierbabuena",
                    Descripcion = "Bebida natural recién preparada de 16 oz con limón persa y hierbabuena fresca.",
                    Categoria = "Bebidas",
                    PrecioUnitario = 15.00m,
                    Disponible = true
                },
                new()
                {
                    Nombre = "Horchata Tradicional",
                    Descripcion = "Horchata casera de arroz con canela y un toque de vainilla (16 oz).",
                    Categoria = "Bebidas",
                    PrecioUnitario = 16.00m,
                    Disponible = true
                }
            };

            context.Productos.AddRange(productos);
            await context.SaveChangesAsync();
        }

        if (!await context.Pedidos.AnyAsync())
        {
            var shuco = await context.Productos.FirstAsync(p => p.Nombre == "Shuco Mixto USAC");
            var horchata = await context.Productos.FirstAsync(p => p.Nombre == "Horchata Tradicional");
            var hamburguesa = await context.Productos.FirstAsync(p => p.Nombre == "Hamburguesa Clásica");
            var papas = await context.Productos.FirstAsync(p => p.Nombre == "Papas Fritas con Queso");
            var limonada = await context.Productos.FirstAsync(p => p.Nombre == "Limonada con Hierbabuena");

            var pedidoDemo1 = new Pedido
            {
                CodigoSeguimiento = "PY-20261227-DEMO01",
                NombreCliente = "Ana López",
                CorreoCliente = "ana.lopez@ejemplo.gt",
                TelefonoCliente = "5555-1234",
                DireccionEntrega = "Edificio T-3, Campus Central USAC, Zona 12",
                Notas = "Entregar en la entrada principal.",
                FechaCreacionUtc = DateTime.UtcNow.AddHours(-3),
                Estado = EstadoPedido.EnPreparacion
            };
            pedidoDemo1.AgregarDetalle(shuco, 2);
            pedidoDemo1.AgregarDetalle(horchata, 2);

            var pedidoDemo2 = new Pedido
            {
                CodigoSeguimiento = "PY-20261226-DEMO02",
                NombreCliente = "Ana López",
                CorreoCliente = "ana.lopez@ejemplo.gt",
                TelefonoCliente = "5555-1234",
                DireccionEntrega = "10a Calle 4-15, Zona 10, Guatemala",
                Notas = "Sin jalapeños en las papas.",
                FechaCreacionUtc = DateTime.UtcNow.AddDays(-1),
                Estado = EstadoPedido.Entregado
            };
            pedidoDemo2.AgregarDetalle(hamburguesa, 1);
            pedidoDemo2.AgregarDetalle(papas, 1);
            pedidoDemo2.AgregarDetalle(limonada, 1);

            context.Pedidos.AddRange(pedidoDemo1, pedidoDemo2);
            await context.SaveChangesAsync();
        }
    }
}
