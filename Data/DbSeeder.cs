using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (await context.Categorias.AnyAsync(cancellationToken))
            return;

        var laptops = new Categoria { Nombre = "Laptops" };
        var smartphones = new Categoria { Nombre = "Smartphones" };
        var audio = new Categoria { Nombre = "Audio" };
        var accesorios = new Categoria { Nombre = "Accesorios" };
        var monitores = new Categoria { Nombre = "Monitores" };

        context.Categorias.AddRange(laptops, smartphones, audio, accesorios, monitores);
        await context.SaveChangesAsync(cancellationToken);

        var productos = new List<Producto>
        {
            new() { Nombre = "Laptop Lenovo IdeaPad 3 Ryzen 5", Precio = 3450.00m, Stock = 8, CategoriaId = laptops.Id },
            new() { Nombre = "Laptop HP Pavilion 15 Core i5", Precio = 4890.50m, Stock = 3, CategoriaId = laptops.Id },
            new() { Nombre = "Laptop ASUS ROG Strix G16", Precio = 8999.00m, Stock = 4, CategoriaId = laptops.Id },

            new() { Nombre = "Smartphone Samsung Galaxy A55", Precio = 2399.00m, Stock = 12, CategoriaId = smartphones.Id },
            new() { Nombre = "Smartphone Xiaomi Redmi Note 13", Precio = 1450.75m, Stock = 20, CategoriaId = smartphones.Id },
            new() { Nombre = "Smartphone Motorola Edge 50", Precio = 2799.99m, Stock = 2, CategoriaId = smartphones.Id },

            new() { Nombre = "Audífonos Sony WH-1000XM5", Precio = 2899.00m, Stock = 6, CategoriaId = audio.Id },
            new() { Nombre = "Parlante JBL Charge 5", Precio = 985.00m, Stock = 15, CategoriaId = audio.Id },
            new() { Nombre = "Audífonos Xiaomi Redmi Buds 5", Precio = 299.90m, Stock = 25, CategoriaId = audio.Id },

            new() { Nombre = "Teclado mecánico Redragon Kumara", Precio = 385.00m, Stock = 9, CategoriaId = accesorios.Id },
            new() { Nombre = "Mouse Logitech G502 Hero", Precio = 420.00m, Stock = 5, CategoriaId = accesorios.Id },
            new() { Nombre = "Mochila para laptop Targus 15.6 pulgadas", Precio = 275.50m, Stock = 14, CategoriaId = accesorios.Id },
            new() { Nombre = "Cable HDMI 2.1 Ugreen 2 metros", Precio = 65.00m, Stock = 30, CategoriaId = accesorios.Id },

            new() { Nombre = "Monitor LG UltraGear 24 pulgadas 165Hz", Precio = 1750.00m, Stock = 7, CategoriaId = monitores.Id },
            new() { Nombre = "Monitor Samsung Odyssey G5 27 pulgadas", Precio = 2490.00m, Stock = 1, CategoriaId = monitores.Id }
        };

        context.Productos.AddRange(productos);
        await context.SaveChangesAsync(cancellationToken);
    }
}
