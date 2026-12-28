# Mini PideYa — Tarea 5 (Grupo 9)

Aplicación web **ASP.NET Core MVC (.NET 10)** con **EF Core SQLite** organizada en una solución **`MiniPideYa.slnx`** de **4 proyectos**, que implementa las historias de usuario **HU-01 (armar pedido con formulario validado y patrón PRG)** y **HU-05 (mis pedidos)**, junto con sus diagramas UML consistentes con el código.

## Integrantes — Grupo 9

| Carné | Nombre completo | Rama | Responsabilidad principal |
| :--- | :--- | :--- | :--- |
| `202300465` | Arelis Esther Orozco Hernández | `feat/dominio-y-persistencia` | Solución `.slnx`, dominio y persistencia EF Core SQLite |
| `202243063` | Jazmin Rocio Lopez Lima | `feat/hu01-armar-pedido` | Servicio de pedidos y HU-01 (formulario validado y PRG) |
| `202200147` | Mario Rodrigo Balam Churunel | `feat/hu05-y-documentacion` | HU-05 (mis pedidos), diagramas UML, PDF y README |

---

## Estructura de la solución (`MiniPideYa.slnx`)

```text
Mini_PideYa/
├── MiniPideYa.slnx                         # Solución .NET 10 en formato .slnx
├── dotnet-tools.json                       # Manifiesto local con dotnet-ef 10.0.16
├── src/
│   ├── MiniPideYa.Domain/                  # 1. Entidades y enumeraciones (sin dependencias)
│   │   ├── Entities/
│   │   │   ├── Pedido.cs
│   │   │   ├── DetallePedido.cs
│   │   │   └── Producto.cs
│   │   └── Enums/
│   │       └── EstadoPedido.cs
│   ├── MiniPideYa.Application/             # 2. Casos de uso, DTOs e interfaces de repositorio
│   │   ├── DTOs/
│   │   │   ├── CrearPedidoRequest.cs
│   │   │   ├── ItemPedidoRequest.cs
│   │   │   └── ResultadoOperacion.cs
│   │   ├── Interfaces/
│   │   │   ├── IPedidoRepository.cs
│   │   │   └── IProductoRepository.cs
│   │   ├── Services/
│   │   │   ├── IPedidoService.cs
│   │   │   └── PedidoService.cs
│   │   └── DependencyInjection.cs
│   ├── MiniPideYa.Infrastructure/          # 3. Persistencia EF Core SQLite y migraciones
│   │   ├── Migrations/
│   │   │   └── 20261227230959_InitialCreate.cs
│   │   ├── Persistence/
│   │   │   ├── Configurations/             # Producto, Pedido, DetallePedido (Fluent API)
│   │   │   ├── DbInitializer.cs            # MigrateAsync() + datos semilla idempotentes
│   │   │   └── MiniPideYaDbContext.cs
│   │   ├── Repositories/
│   │   │   ├── PedidoRepository.cs
│   │   │   └── ProductoRepository.cs
│   │   └── DependencyInjection.cs
│   └── MiniPideYa.Web/                     # 4. Presentación ASP.NET Core MVC
│       ├── Controllers/
│       │   ├── HomeController.cs
│       │   └── PedidosController.cs
│       ├── ViewModels/                     # DataAnnotations + IValidatableObject
│       ├── Views/
│       │   ├── Home/Index.cshtml
│       │   ├── Pedidos/Crear.cshtml        # HU-01
│       │   ├── Pedidos/Confirmacion.cshtml # Destino PRG de HU-01
│       │   ├── Pedidos/MisPedidos.cshtml   # HU-05
│       │   ├── Pedidos/Detalle.cshtml      # Detalle y línea de estado (HU-05)
│       │   └── Shared/_Layout.cshtml
│       ├── wwwroot/                        # Bootstrap 5, jQuery Validation, site.css, site.js
│       ├── appsettings.json                # ConnectionStrings:DefaultConnection
│       └── Program.cs
└── docs/
    ├── MiniPideYa_Diagramas.pdf            # PDF único con portada + 3 diagramas UML
    └── diagramas/
        ├── 01-clases-mvc.mmd               # Fuente Mermaid: Diagrama de clases MVC
        ├── 02-componentes.mmd              # Fuente Mermaid: Diagrama de componentes
        ├── 03-despliegue.mmd               # Fuente Mermaid: Diagrama de despliegue
        └── diagramas.html                  # Fuente HTML/SVG vectorial del PDF
```

### Regla de dependencias entre proyectos

- `MiniPideYa.Domain` → sin dependencias.
- `MiniPideYa.Application` → referencia a `MiniPideYa.Domain`.
- `MiniPideYa.Infrastructure` → referencia a `MiniPideYa.Application` y `MiniPideYa.Domain`.
- `MiniPideYa.Web` → referencia a `MiniPideYa.Application` y `MiniPideYa.Infrastructure`.

---

## Cómo ejecutarlo

### Requisitos previos

- **.NET SDK 10.0 o superior** (verificado con SDK 11.0.100 y runtime `Microsoft.AspNetCore.App 10.0.15`).
- No se requiere instalar un servidor de base de datos externo: **SQLite** se guarda en `src/MiniPideYa.Web/Data/minipideya.db`.

### Pasos

```bash
# 1. Restaurar dependencias y herramientas locales
dotnet restore MiniPideYa.slnx
dotnet tool restore

# 2. Compilar los 4 proyectos
dotnet build MiniPideYa.slnx --no-restore

# 3. (Opcional) Aplicar migraciones manualmente
#    Nota: la app también las ejecuta automáticamente al iniciar vía DbInitializer.
dotnet ef database update \
  --project src/MiniPideYa.Infrastructure/MiniPideYa.Infrastructure.csproj \
  --startup-project src/MiniPideYa.Web/MiniPideYa.Web.csproj

# 4. Ejecutar la aplicación web
dotnet run --project src/MiniPideYa.Web/MiniPideYa.Web.csproj
```

### URLs locales

- HTTP: `http://localhost:5169`
- HTTPS: `https://localhost:7200` (con perfil `https`)

### Datos semilla precargados

Al iniciar por primera vez, `DbInitializer.InicializarAsync()` aplica la migración `InitialCreate` e inserta de forma idempotente:

- **8 productos** distribuidos en 5 categorías (*Hamburguesas*, *Antojitos*, *Pizzas*, *Acompañamientos*, *Bebidas*), con precios en quetzales (`Q`).
- **2 pedidos de demostración** para probar **HU-05** de inmediato:
  - `PY-20261227-DEMO01` — `ana.lopez@ejemplo.gt` — Estado: *En preparación* (`Q88.00`)
  - `PY-20261226-DEMO02` — `ana.lopez@ejemplo.gt` — Estado: *Entregado* (`Q84.00`)

### Crear nuevas migraciones (si modificas el modelo)

```bash
dotnet ef migrations add <NombreMigracion> \
  --project src/MiniPideYa.Infrastructure/MiniPideYa.Infrastructure.csproj \
  --startup-project src/MiniPideYa.Web/MiniPideYa.Web.csproj \
  --output-dir Migrations
```

---

## Validación y patrón PRG (Post-Redirect-Get) en HU-01

1. **`GET /Pedidos/Crear`**: carga el catálogo disponible desde SQLite y genera el token CSRF (`AntiForgeryToken`).
2. **Validación en cliente**: `jquery-validate` + `jquery-validate-unobtrusive` y resumen estimado en vivo con `wwwroot/js/site.js`.
3. **`POST /Pedidos/Crear`**: protegido con `[ValidateAntiForgeryToken]`. Valida DataAnnotations (`[Required]`, `[EmailAddress]`, `[Phone]`, `[StringLength]`, `[Range]`), `IValidatableObject` y regla de al menos un producto con cantidad > 0.
   - **Si hay errores**: retorna `200 OK` con la misma vista, mensajes de error y cantidades preservadas.
   - **Si es válido**: `PedidoService.CrearPedidoAsync` consulta los precios reales en SQLite, recalcula subtotales y total en servidor, persiste el pedido y **responde `302 Redirect`** hacia `GET /Pedidos/Confirmacion/{id}` guardando el aviso en `TempData`.
4. **`GET /Pedidos/Confirmacion/{id}`**: muestra el código de seguimiento y resumen. Refrescar (`F5`) no duplica el pedido.

---

## Tabla de trazabilidad por historia de usuario

| Historia | Criterio / Flujo | Ruta HTTP | Controlador / Acción | ViewModel / DTO | Vista Razor | Servicio / Dominio | Repositorio / Tabla SQLite | Diagramas |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **HU-01** | Mostrar menú disponible agrupado por categoría | `GET /Pedidos/Crear` | `PedidosController.Crear()` | `CrearPedidoViewModel`, `ItemCatalogoViewModel` | `Views/Pedidos/Crear.cshtml` | `IPedidoService.ObtenerCatalogoAsync()` | `ProductoRepository` → `Productos` | Clases MVC, Componentes |
| **HU-01** | Validar datos del cliente y al menos 1 producto (0–50 uds) | `POST /Pedidos/Crear` | `PedidosController.Crear(model)` `[ValidateAntiForgeryToken]` | `CrearPedidoViewModel` (`IValidatableObject`, DataAnnotations) | `Views/Pedidos/Crear.cshtml` (`asp-validation-summary`) | `PedidoService.CrearPedidoAsync()` → `ResultadoOperacion<Pedido>` | `ProductoRepository.ObtenerPorIdsAsync()` → `Productos` | Clases MVC, Componentes |
| **HU-01** | Calcular subtotales/total en servidor y generar código único | `POST /Pedidos/Crear` | `PedidosController.Crear(model)` | `CrearPedidoRequest`, `ItemPedidoRequest` | — | `Pedido.AgregarDetalle()`, `RecalcularTotal()`, `DetallePedido.CalcularSubtotal()` | `PedidoRepository.AgregarAsync()` → `Pedidos`, `DetallesPedido` | Clases MVC, Despliegue |
| **HU-01** | Evitar envíos duplicados mediante **PRG** (302 → GET) | `POST /Pedidos/Crear` → `302` → `GET /Pedidos/Confirmacion/{id}` | `PedidosController.Confirmacion(id)` | `PedidoDetalleViewModel`, `LineaPedidoDetalleViewModel` | `Views/Pedidos/Confirmacion.cshtml` | `IPedidoService.ObtenerDetallePedidoAsync(id)` | `PedidoRepository.ObtenerPorIdAsync()` → `Pedidos`, `DetallesPedido` | Clases MVC, Componentes, Despliegue |
| **HU-05** | Listar historial de pedidos ordenado del más reciente | `GET /Pedidos/MisPedidos` | `PedidosController.MisPedidos(correo, codigo)` | `MisPedidosViewModel`, `PedidoResumenViewModel` | `Views/Pedidos/MisPedidos.cshtml` | `IPedidoService.ConsultarMisPedidosAsync()` | `PedidoRepository.ObtenerPorClienteAsync()` → `Pedidos`, `DetallesPedido` | Clases MVC, Componentes |
| **HU-05** | Filtrar por correo electrónico o código de seguimiento | `GET /Pedidos/MisPedidos?correo=...&codigoSeguimiento=...` | `PedidosController.MisPedidos(correo, codigo)` | `MisPedidosViewModel` | `Views/Pedidos/MisPedidos.cshtml` | `PedidoService.ConsultarMisPedidosAsync()` | Índices `IX_Pedidos_CorreoCliente` y `IX_Pedidos_CodigoSeguimiento` | Clases MVC, Componentes, Despliegue |
| **HU-05** | Consultar detalle y línea de progreso del estado | `GET /Pedidos/Detalle/{id}` | `PedidosController.Detalle(id)` | `PedidoDetalleViewModel`, `EstadoPedido` | `Views/Pedidos/Detalle.cshtml` | `IPedidoService.ObtenerDetallePedidoAsync(id)` | `PedidoRepository.ObtenerPorIdAsync()` → `Pedidos`, `DetallesPedido` | Clases MVC, Componentes |
| **Base** | Portada con acceso rápido a HU-01 y HU-05 | `GET /` | `HomeController.Index()` | `ViewBag` (conteo catálogo) | `Views/Home/Index.cshtml` | `IPedidoService.ObtenerCatalogoAsync()` | `ProductoRepository` → `Productos` | Clases MVC, Componentes |

---

## Diagramas UML (consistentes con el código)

El PDF único listo para entrega en Moodle se encuentra en:

- **[`docs/MiniPideYa_Diagramas.pdf`](docs/MiniPideYa_Diagramas.pdf)** (4 páginas A4 horizontal: portada + 3 diagramas vectoriales).

Fuentes editables incluidos en el repositorio:

- [`docs/diagramas/01-clases-mvc.mmd`](docs/diagramas/01-clases-mvc.mmd) — Diagrama de clases MVC (`Controllers`, `ViewModels`, `Application`, `Domain`, `Infrastructure`).
- [`docs/diagramas/02-componentes.mmd`](docs/diagramas/02-componentes.mmd) — Diagrama de componentes de los 4 proyectos, interfaces y SQLite.
- [`docs/diagramas/03-despliegue.mmd`](docs/diagramas/03-despliegue.mmd) — Diagrama de despliegue (.NET 10 Runtime, Kestrel `:5169`/`:7200`, artefactos `.dll` y `Data/minipideya.db`).
- [`docs/diagramas/diagramas.html`](docs/diagramas/diagramas.html) — Fuente HTML/SVG utilizada para generar el PDF.

---

## Verificación realizada

- Compilación limpia de `MiniPideYa.slnx` en `net10.0`: **0 errores, 0 advertencias**.
- Migración EF Core `20261227230959_InitialCreate` generada y aplicada en SQLite con tablas `Productos`, `Pedidos`, `DetallesPedido` e índices únicos/foráneos.
- Pruebas HTTP de extremo a extremo contra Kestrel:
  - `GET /` → `200 OK`
  - `GET /Pedidos/Crear` → `200 OK` (8 productos semilla y token CSRF)
  - `POST /Pedidos/Crear` inválido → `200 OK` mostrando los 5 errores de validación (nombre, correo, teléfono, dirección y al menos un producto)
  - `POST /Pedidos/Crear` válido → `302 Redirect` hacia `/Pedidos/Confirmacion/{id}` (**PRG confirmado**)
  - `GET /Pedidos/Confirmacion/{id}` → `200 OK` con banner PRG y total recalculado en servidor
  - `GET /Pedidos/Detalle/{id}` → `200 OK` con línea de estado
  - `GET /Pedidos/MisPedidos` (general y filtrado por correo) → `200 OK`
- El PDF `docs/MiniPideYa_Diagramas.pdf` fue inspeccionado visualmente página por página.
