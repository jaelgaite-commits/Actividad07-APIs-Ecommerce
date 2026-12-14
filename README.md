# Ecosistema E-Commerce — API RESTful (ASP.NET Core + PostgreSQL)

**Actividad 7 — APIs RESTful: Ecosistema E-Commerce**  
**Asignatura:** Programación Web I  
**Estudiante:** Jael Gaite Perez  
**Docente:** Ing. Nelson Huanca  
**Carrera:** Ingeniería de Sistemas — Universidad Privada Domingo Savio (Tarija, Bolivia)

API RESTful desarrollada en **ASP.NET Core (.NET 11)** con **Entity Framework Core** y **PostgreSQL**, que implementa tres servicios web interconectados para un comercio electrónico (ODS 8 y 9): catálogo inteligente con filtros dinámicos, checkout transaccional con control de stock y analítica de ventas e inventario crítico.

---

## Arquitectura (separación de responsabilidades)

El proyecto sigue el patrón **MVC/API** con capas estrictamente separadas. El controlador nunca conoce el `DbContext` y nunca expone entidades POCO: solo trabaja con DTOs.

| Carpeta | Capa | Responsabilidad |
|---|---|---|
| `Models/` | Dominio (POCO) | Entidades puras de C# y sus relaciones: `Categoria`, `Producto`, `Pedido`, `DetallePedido`. |
| `DTOs/` | Contratos | Records de entrada/salida para recibir y devolver JSON sin exponer entidades (prevención de over-posting). |
| `Interfaces/` | Contratos de capas | `IProductoRepository`, `IPedidoRepository`, `IReporteRepository`, `IUnitOfWork`, `ICatalogoService`, `ICheckoutService`, `IReporteService`. |
| `Repositories/` | Acceso a datos | Encapsulan exclusivamente EF Core y LINQ (`AsNoTracking`, consultas dinámicas, agregaciones en SQL, transacción). |
| `Services/` | Lógica de negocio | Reglas complejas: cálculo de totales en servidor (Zero Trust), validación y descuento de stock, consolidación de ítems. |
| `Controllers/Api/` | Capa HTTP | Controladores delgados con `[ApiController]`: validan `ModelState`, delegan a la capa de servicio y devuelven códigos HTTP (200, 201, 400, 404, 409). |
| `Data/` | Persistencia | `ApplicationDbContext` (mapeo EF Core), `DbSeeder` (categorías y productos iniciales) y factory de design-time. |
| `Migrations/` | Esquema BD | Migraciones de EF Core que crean las tablas en PostgreSQL. |

Inyección de dependencias registrada en `Program.cs` con `AddScoped`.

---

## Requisitos

- [.NET SDK 11](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (probado con PostgreSQL 18) en `localhost:5432`

---

## Configuración de la base de datos

1. Crea el usuario y la base de datos (con el usuario `postgres`):

```sql
CREATE USER ecommerce_app WITH PASSWORD 'EcommerceApp2026';
CREATE DATABASE ecommerce_db OWNER ecommerce_app;
```

2. La cadena de conexión está en `appsettings.json`:

```
Host=localhost;Port=5432;Database=ecommerce_db;Username=ecommerce_app;Password=EcommerceApp2026
```

> Si usas otro usuario/contraseña de PostgreSQL, solo edita `ConnectionStrings:ConexionEcommerce`.

No hace falta crear tablas ni insertar datos manualmente: al iniciar, la aplicación aplica las migraciones (`Database.MigrateAsync`) y el `DbSeeder` carga 5 categorías y 15 productos de una tienda de tecnología si la base está vacía.

---

## Ejecución

```bash
dotnet restore
dotnet run
```

La API queda en **http://localhost:5080** y la documentación interactiva **Swagger UI** en:

```
http://localhost:5080/swagger
```

---

## Endpoints

### Servicio 1 — Catálogo inteligente (GET)

`GET /api/productos/buscar?categoriaId=&precioMax=&soloDisponibles=&termino=`

Todos los filtros son opcionales y combinables. El repositorio construye la consulta LINQ con `AsQueryable()` (ejecución diferida), aplica `.Where()` solo para los filtros recibidos, ordena alfabéticamente, usa `.AsNoTracking()` y proyecta con `.Select()` hacia `ProductoCatalogoDto` (incluye el nombre de la categoría calculado en la base de datos).

Ejemplo con filtros combinados:

```http
GET /api/productos/buscar?categoriaId=1&precioMax=5000&soloDisponibles=true
```

Respuesta `200 OK`:

```json
[
  {
    "id": 2,
    "nombre": "Laptop HP Pavilion 15 Core i5",
    "precio": 4890.50,
    "stock": 3,
    "categoria": "Laptops"
  },
  {
    "id": 1,
    "nombre": "Laptop Lenovo IdeaPad 3 Ryzen 5",
    "precio": 3450.00,
    "stock": 8,
    "categoria": "Laptops"
  }
]
```

### Servicio 2 — Checkout transaccional (POST)

`POST /api/pedidos`

Recibe un `CrearPedidoDto` (cliente + ítems). El precio y el total se calculan **exclusivamente en el servidor** con el `decimal` almacenado en la base de datos (**Zero Trust**: el DTO ni siquiera acepta precios del cliente). El proceso completo corre dentro de una transacción de base de datos: si algún producto no existe se revierte y responde `404 NotFound`; si el stock es insuficiente se revierte y responde `409 Conflict`; si todo es válido, descuenta el stock, guarda `Pedido` + `DetallePedido`, confirma la transacción y responde `201 Created`.

```http
POST /api/pedidos
Content-Type: application/json

{
  "clienteNombre": "Jael Gaite Perez",
  "clienteEmail": "jael@ejemplo.com",
  "items": [
    { "productoId": 1, "cantidad": 2 },
    { "productoId": 3, "cantidad": 1 }
  ]
}
```

Respuesta `201 Created`:

```json
{
  "pedidoId": 1,
  "fecha": "2026-12-14T23:40:00.0000000Z",
  "cliente": "Jael Gaite Perez",
  "total": 15899.00,
  "totalArticulos": 3
}
```

Errores controlados:

| Caso | Código | Cuerpo |
|---|---|---|
| Contrato inválido (email, cantidad, lista vacía, etc.) | `400 Bad Request` | `ValidationProblemDetails` automático de `[ApiController]` |
| Producto inexistente | `404 Not Found` | `{ "mensaje": "El producto con Id 99 no existe." }` |
| Stock insuficiente | `409 Conflict` | `{ "mensaje": "Stock insuficiente para '...'. Stock disponible: X, cantidad solicitada: Y." }` |

### Servicio 3 — Analítica e inventario crítico (GET)

`GET /api/reportes/resumen-ecommerce`

Consultas de agregación LINQ ejecutadas en el servidor SQL (`GroupBy`, `Sum`, `Count`, `OrderByDescending`, `Take`) con `.AsNoTracking()`:

- Ingresos totales acumulados y cantidad total de pedidos.
- Top 3 de productos más vendidos (agrupando `DetallePedido` por producto).
- Alertas de stock crítico (productos con `Stock <= 5`).

Respuesta `200 OK`:

```json
{
  "ingresosTotales": 15899.00,
  "totalPedidos": 1,
  "topProductos": [
    { "productoId": 1, "nombre": "Laptop Lenovo IdeaPad 3 Ryzen 5", "cantidadVendida": 2, "ingresoGenerado": 6900.00 },
    { "productoId": 3, "nombre": "Laptop ASUS ROG Strix G16", "cantidadVendida": 1, "ingresoGenerado": 8999.00 }
  ],
  "alertasStock": [
    { "productoId": 15, "nombre": "Monitor Samsung Odyssey G5 27 pulgadas", "stockActual": 1 },
    { "productoId": 6, "nombre": "Smartphone Motorola Edge 50", "stockActual": 2 },
    { "productoId": 2, "nombre": "Laptop HP Pavilion 15 Core i5", "stockActual": 3 }
  ]
}
```

---

## Pruebas rápidas con curl

```bash
# Servicio 1: dos filtros combinados
curl "http://localhost:5080/api/productos/buscar?categoriaId=1&precioMax=5000&soloDisponibles=true"

# Servicio 2: compra exitosa
curl -X POST "http://localhost:5080/api/pedidos" -H "Content-Type: application/json" \
  -d '{"clienteNombre":"Jael Gaite Perez","clienteEmail":"jael@ejemplo.com","items":[{"productoId":1,"cantidad":2},{"productoId":3,"cantidad":1}]}'

# Servicio 2: error por stock insuficiente (409 Conflict)
curl -X POST "http://localhost:5080/api/pedidos" -H "Content-Type: application/json" \
  -d '{"clienteNombre":"Jael Gaite Perez","clienteEmail":"jael@ejemplo.com","items":[{"productoId":15,"cantidad":50}]}'

# Servicio 3: resumen analítico
curl "http://localhost:5080/api/reportes/resumen-ecommerce"
```

---

## Estructura del repositorio

```
EcommerceApi/
├── Controllers/Api/        # ProductosApiController, PedidosApiController, ReportesApiController
├── Data/                   # ApplicationDbContext, DbSeeder, factory design-time
├── DTOs/                   # ProductoCatalogoDto, CrearPedidoDto, PedidoConfirmadoDto, ResumenEcommerceDto...
├── Interfaces/             # Contratos de repositorios, servicios y unidad de trabajo
├── Migrations/             # Migración InitialCreate (EF Core)
├── Models/                 # Categoria, Producto, Pedido, DetallePedido
├── Properties/             # launchSettings.json
├── Repositories/           # ProductoRepository, PedidoRepository, ReporteRepository, UnitOfWork
├── Services/               # CatalogoService, CheckoutService, ReporteService
├── .gitignore
├── appsettings.json
├── EcommerceApi.csproj
├── Program.cs
└── README.md
```
