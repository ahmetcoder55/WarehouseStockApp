using Microsoft.EntityFrameworkCore;
using WarehouseStockApp.DataAccess.Data.Context;
using WarehouseStockApp.Entities.Models;

namespace WarehouseStockApp.DataAccess.Concrete.Data.Seed;

public class DbSeeder
{
    private readonly WarehouseDbContext _context;

    public DbSeeder(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        bool hasAnyProduct = await _context.Products.AnyAsync();
        if (hasAnyProduct)
        {
            return;
        }

        DateTime baseTime = new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc);

        List<Product> products = new List<Product>
        {
            new Product
            {
                Sku = "ELK-1001",
                Name = "Endüstriyel Barkod Okuyucu",
                StockQuantity = 25,
                MinimumStockLevel = 5,
                CreatedAt = baseTime
            },
            new Product
            {
                Sku = "ELK-1002",
                Name = "Termal Etiket Yazıcı",
                StockQuantity = 4,
                MinimumStockLevel = 5,
                CreatedAt = baseTime.AddMinutes(10)
            },
            new Product
            {
                Sku = "AMBL-2001",
                Name = "Oluklu Mukavva Koli (50x40x30)",
                StockQuantity = 320,
                MinimumStockLevel = 50,
                CreatedAt = baseTime.AddMinutes(20)
            },
            new Product
            {
                Sku = "AMBL-2002",
                Name = "Endüstriyel Streç Film 50cm",
                StockQuantity = 8,
                MinimumStockLevel = 15,
                CreatedAt = baseTime.AddMinutes(30)
            },
            new Product
            {
                Sku = "ISG-3001",
                Name = "Çelik Burunlu İş Ayakkabısı 42",
                StockQuantity = 18,
                MinimumStockLevel = 6,
                CreatedAt = baseTime.AddMinutes(40)
            },
            new Product
            {
                Sku = "ISG-3002",
                Name = "Reflektörlü Depo Yeleği",
                StockQuantity = 0,
                MinimumStockLevel = 10,
                CreatedAt = baseTime.AddMinutes(50)
            }
        };

        await _context.Products.AddRangeAsync(products);
        await _context.SaveChangesAsync();

        List<StockMovement> movements = new List<StockMovement>();

        foreach (Product product in products)
        {
            if (product.StockQuantity > 0)
            {
                movements.Add(new StockMovement
                {
                    ProductId = product.Id,
                    MovementType = MovementType.StockIn,
                    Quantity = product.StockQuantity,
                    Note = "Seed başlangıç stoğu",
                    CreatedAt = product.CreatedAt.AddMinutes(1)
                });
            }
        }

        Product? firstProduct = products.FirstOrDefault(p => p.Sku == "ELK-1001");
        if (firstProduct is not null && firstProduct.StockQuantity >= 3)
        {
            firstProduct.StockQuantity -= 3;
            _context.Products.Update(firstProduct);

            movements.Add(new StockMovement
            {
                ProductId = firstProduct.Id,
                MovementType = MovementType.StockOut,
                Quantity = 3,
                Note = "Seed örnek sevkiyat çıkışı",
                CreatedAt = baseTime.AddHours(2)
            });
        }

        if (movements.Count > 0)
        {
            await _context.StockMovements.AddRangeAsync(movements);
            await _context.SaveChangesAsync();
        }
    }
}