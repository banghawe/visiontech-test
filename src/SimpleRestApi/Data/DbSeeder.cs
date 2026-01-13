using SimpleRestApi.Models;

namespace SimpleRestApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Skip if data already exists
        if (context.Products.Any())
        {
            return;
        }

        var products = new List<Product>
        {
            new()
            {
                Name = "Laptop Pro 15",
                Description = "High-performance laptop with 15-inch display, 16GB RAM, and 512GB SSD",
                Price = 1299.99m,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse with adjustable DPI settings",
                Price = 29.99m,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "Mechanical Keyboard",
                Description = "RGB mechanical keyboard with Cherry MX switches",
                Price = 149.99m,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "27-inch Monitor",
                Description = "4K UHD monitor with HDR support and USB-C connectivity",
                Price = 449.99m,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "USB-C Hub",
                Description = "7-in-1 USB-C hub with HDMI, USB-A, and SD card slots",
                Price = 59.99m,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
}
