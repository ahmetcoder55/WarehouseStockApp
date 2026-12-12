//WarehouseStockApp UI
using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WarehouseStockApp.Business.Abstract.UnitOfWorks;
using WarehouseStockApp.Business.Concrete.DTOs;
using WarehouseStockApp.Business.Concrete.UnitOfWorks;
using WarehouseStockApp.Business.Services;
using WarehouseStockApp.DataAccess.Concrete.Data.Seed;
using WarehouseStockApp.DataAccess.Concrete.Repositories;
using WarehouseStockApp.DataAccess.Concrete.UnitOfWorks;
using WarehouseStockApp.DataAccess.Data.Context;
using WarehouseStockApp.Entities.Models;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string dbPath = Path.Combine(AppContext.BaseDirectory, "warehouse.db");
string exportDirectory = Path.Combine(AppContext.BaseDirectory, "Exports");

DbContextOptionsBuilder<WarehouseDbContext> optionsBuilder = new DbContextOptionsBuilder<WarehouseDbContext>();
optionsBuilder.UseSqlite($"Data Source={dbPath}");

await using WarehouseDbContext dbContext = new WarehouseDbContext(optionsBuilder.Options);
await dbContext.Database.EnsureCreatedAsync();
DbSeeder dbSeeder = new DbSeeder(dbContext);
await dbSeeder.SeedAsync();
EfProductDal productDal = new EfProductDal(dbContext);
EfStockMovementDal stockMovementDal = new EfStockMovementDal(dbContext);

await using EfUnitOfWork dataUnitOfWork = new EfUnitOfWork(dbContext, productDal, stockMovementDal);

ProductManager productManager = new ProductManager(dataUnitOfWork);
StockMovementManager stockMovementManager = new StockMovementManager(dataUnitOfWork);
IBusinessUnitOfWork business = new BusinessUnitOfWork(productManager, stockMovementManager);

PrintBanner(dbPath);

while (true)
{
    PrintMainMenu();

    string choice = ReadTrimmedLine("Seçiminiz: ");
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            await HandleAddProductAsync(business);
            break;

        case "2":
            await HandleUpdateProductAsync(business);
            break;

        case "3":
            await HandleDeleteProductAsync(business);
            break;

        case "4":
            await HandleGetProductByIdAsync(business);
            break;

        case "5":
            await HandleListAllProductsAsync(business);
            break;

        case "6":
            await HandleSearchProductsAsync(business);
            break;

        case "7":
            await HandleListLowStockProductsAsync(business);
            break;

        case "8":
            await HandleRecordMovementAsync(business, MovementType.StockIn);
            break;

        case "9":
            await HandleRecordMovementAsync(business, MovementType.StockOut);
            break;

        case "10":
            await HandleBulkStockInAsync(business);
            break;

        case "11":
            await HandleStockAdjustmentAsync(business);
            break;

        case "12":
            await HandleGetMovementByIdAsync(business);
            break;

        case "13":
            await HandleListMovementsByProductAsync(business);
            break;

        case "14":
            await HandleDeleteMovementAsync(business);
            break;

        case "15":
            await HandleShowWarehouseSummaryAsync(business);
            break;

        case "16":
            await HandleSeedSampleDataAsync(business);
            break;

        case "17":
            await HandleExportProductsToCsvAsync(business, exportDirectory);
            break;

        case "18":
            await HandleExportMovementsToCsvAsync(business, exportDirectory);
            break;

        case "19":
            Console.Clear();
            PrintBanner(dbPath);
            break;

        case "0":
            PrintInfo("Depo Yönetim Sisteminden çıkış yapılıyor. İyi çalışmalar!");
            return;

        default:
            PrintError("Geçersiz seçim yaptınız. Lütfen menüdeki numaralardan birini girin.");
            break;
    }

    PauseForUser();
}

static void PrintBanner(string dbPath)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("====================================================================================");
    Console.WriteLine("                     WAREHOUSE STOCK APP - DEPO YÖNETİM SİSTEMİ                     ");
    Console.WriteLine("====================================================================================");
    Console.ResetColor();
    Console.WriteLine($"Veritabanı Yolu : {dbPath}");
    Console.WriteLine($"Sistem Zamanı   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    Console.WriteLine("====================================================================================");
}

static void PrintMainMenu()
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("----------------------------------- ANA MENÜ ---------------------------------------");
    Console.ResetColor();
    Console.WriteLine(" [ÜRÜN İŞLEMLERİ]");
    Console.WriteLine("  1.  Yeni Ürün Ekle");
    Console.WriteLine("  2.  Ürün Bilgilerini Güncelle (Update)");
    Console.WriteLine("  3.  Ürün Sil (Delete)");
    Console.WriteLine("  4.  ID ile Ürün Detayı Getir (GetById)");
    Console.WriteLine("  5.  Tüm Ürünleri Tablo Olarak Listele");
    Console.WriteLine("  6.  SKU veya Ürün Adı ile Arama Yap");
    Console.WriteLine("  7.  Kritik Stok Seviyesindeki Ürünleri Listele");
    Console.WriteLine();
    Console.WriteLine(" [STOK HAREKETİ İŞLEMLERİ]");
    Console.WriteLine("  8.  Tekli Stok Girişi (+)");
    Console.WriteLine("  9.  Tekli Stok Çıkışı (-)");
    Console.WriteLine("  10. Toplu Stok Girişi (Çoklu Ürün)");
    Console.WriteLine("  11. Sayım Farkı / Hedef Stok Düzeltmesi");
    Console.WriteLine("  12. ID ile Stok Hareketi Detayı Getir (GetById)");
    Console.WriteLine("  13. Ürüne Ait Tüm Stok Hareketlerini Listele");
    Console.WriteLine("  14. Stok Hareketi Kaydını Sil (Delete)");
    Console.WriteLine();
    Console.WriteLine(" [RAPORLAMA VE ARAÇLAR]");
    Console.WriteLine("  15. Depo Genel Durum Özeti (Dashboard)");
    Console.WriteLine("  16. Test İçin Örnek Depo Verileri Yükle (Seed)");
    Console.WriteLine("  17. Ürün Listesini CSV Dosyasına Aktar");
    Console.WriteLine("  18. Bir Ürünün Stok Hareketlerini CSV Dosyasına Aktar");
    Console.WriteLine("  19. Ekranı Temizle");
    Console.WriteLine("  0.  Çıkış");
    Console.WriteLine("------------------------------------------------------------------------------------");
}

static void PauseForUser()
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write("Devam etmek için Enter tuşuna basın...");
    Console.ResetColor();
    Console.ReadLine();
}

static string ReadTrimmedLine(string prompt)
{
    Console.Write(prompt);
    return (Console.ReadLine() ?? string.Empty).Trim();
}

static bool TryReadPositiveInt(string prompt, out int value)
{
    Console.Write(prompt);
    string input = (Console.ReadLine() ?? string.Empty).Trim();
    if (!int.TryParse(input, out value) || value <= 0)
    {
        value = 0;
        return false;
    }
    return true;
}

static bool TryReadNonNegativeInt(string prompt, out int value)
{
    Console.Write(prompt);
    string input = (Console.ReadLine() ?? string.Empty).Trim();
    if (!int.TryParse(input, out value) || value < 0)
    {
        value = 0;
        return false;
    }
    return true;
}

static void PrintSuccess(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"[BAŞARILI] {message}");
    Console.ResetColor();
}

static void PrintError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"[HATA] {message}");
    Console.ResetColor();
}

static void PrintWarning(string message)
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine($"[UYARI] {message}");
    Console.ResetColor();
}

static void PrintInfo(string message)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"[BİLGİ] {message}");
    Console.ResetColor();
}

static string TruncateText(string text, int maxLength)
{
    if (string.IsNullOrEmpty(text))
        return string.Empty;

    if (text.Length <= maxLength)
        return text;

    if (maxLength <= 3)
        return text[..maxLength];

    return text[..(maxLength - 3)] + "...";
}

static void RenderProductTable(List<ProductDto> products, string title)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"=== {title} (Toplam: {products.Count} kayıt) ===");
    Console.ResetColor();

    if (products.Count == 0)
    {
        PrintWarning("Gösterilecek ürün kaydı bulunamadı.");
        return;
    }

    string separator = "+------+----------------+------------------------------+----------+----------+----------+---------------------+";
    Console.WriteLine(separator);
    Console.WriteLine("| ID   | SKU            | Ürün Adı                     | Stok     | Min Stok | Durum    | Oluşturulma Tarihi  |");
    Console.WriteLine(separator);

    foreach (ProductDto p in products)
    {
        string statusText = p.IsLowStock ? "KRİTİK" : "NORMAL";
        if (p.StockQuantity == 0)
        {
            statusText = "TÜKENDİ";
        }

        if (p.IsLowStock)
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }

        Console.WriteLine(
            $"| {p.Id,-4} | {TruncateText(p.Sku, 14),-14} | {TruncateText(p.Name, 28),-28} | {p.StockQuantity,8} | {p.MinimumStockLevel,8} | {statusText,-8} | {p.CreatedAt:yyyy-MM-dd HH:mm,-19} |");

        Console.ResetColor();
    }

    Console.WriteLine(separator);
}

static void RenderMovementTable(List<StockMovementDto> movements, string title)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"=== {title} (Toplam: {movements.Count} hareket) ===");
    Console.ResetColor();

    if (movements.Count == 0)
    {
        PrintWarning("Gösterilecek stok hareketi bulunamadı.");
        return;
    }

    string separator = "+------+---------+-------------+----------+----------------------------------+---------------------+";
    Console.WriteLine(separator);
    Console.WriteLine("| ID   | Ürün ID | Hareket     | Miktar   | Açıklama / Not                   | Tarih               |");
    Console.WriteLine(separator);

    foreach (StockMovementDto m in movements)
    {
        string typeLabel = m.MovementType == MovementType.StockIn ? "GİRİŞ (+)" : "ÇIKIŞ (-)";
        Console.ForegroundColor = m.MovementType == MovementType.StockIn ? ConsoleColor.Green : ConsoleColor.Yellow;

        Console.WriteLine(
            $"| {m.Id,-4} | {m.ProductId,-7} | {typeLabel,-11} | {m.Quantity,8} | {TruncateText(m.Note, 32),-32} | {m.CreatedAt:yyyy-MM-dd HH:mm,-19} |");

        Console.ResetColor();
    }

    Console.WriteLine(separator);
}

static async Task HandleAddProductAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- YENİ ÜRÜN EKLEME ---");

    string sku = ReadTrimmedLine("SKU Kodu (Örn: ELK-1001): ");
    if (string.IsNullOrWhiteSpace(sku))
    {
        PrintError("SKU kodu boş bırakılamaz.");
        return;
    }

    string name = ReadTrimmedLine("Ürün Adı: ");
    if (string.IsNullOrWhiteSpace(name))
    {
        PrintError("Ürün adı boş bırakılamaz.");
        return;
    }

    if (!TryReadNonNegativeInt("Başlangıç Stok Miktarı: ", out int initialStock))
    {
        PrintError("Başlangıç stoğu 0 veya pozitif bir tam sayı olmalıdır.");
        return;
    }

    if (!TryReadNonNegativeInt("Kritik Stok Uyarı Seviyesi: ", out int minStock))
    {
        PrintError("Kritik stok seviyesi 0 veya pozitif bir tam sayı olmalıdır.");
        return;
    }

    CreateProductDto dto = new CreateProductDto
    {
        Sku = sku,
        Name = name,
        InitialStock = initialStock,
        MinimumStockLevel = minStock
    };

    var result = await business.Products.AddAsync(dto);
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    ProductDto created = result.Data!;
    PrintSuccess(result.Message);
    RenderProductTable(new List<ProductDto> { created }, "Eklenen Ürün Bilgisi");
}

static async Task HandleUpdateProductAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- ÜRÜN GÜNCELLEME ---");

    if (!TryReadPositiveInt("Güncellenecek Ürün ID: ", out int id))
    {
        PrintError("Geçerli bir pozitif Ürün ID girin.");
        return;
    }

    var existingResult = await business.Products.GetByIdAsync(id);
    if (!existingResult.Success)
    {
        PrintError(existingResult.Message);
        return;
    }

    ProductDto current = existingResult.Data!;
    RenderProductTable(new List<ProductDto> { current }, "Mevcut Ürün Kaydı");

    PrintInfo("Değiştirmek istemediğiniz alanlar için Enter tuşuna basabilirsiniz.");

    string skuInput = ReadTrimmedLine($"Yeni SKU [{current.Sku}]: ");
    string finalSku = string.IsNullOrWhiteSpace(skuInput) ? current.Sku : skuInput;

    string nameInput = ReadTrimmedLine($"Yeni Ürün Adı [{current.Name}]: ");
    string finalName = string.IsNullOrWhiteSpace(nameInput) ? current.Name : nameInput;

    string minStockInput = ReadTrimmedLine($"Yeni Kritik Stok Seviyesi [{current.MinimumStockLevel}]: ");
    int finalMinStock = current.MinimumStockLevel;
    if (!string.IsNullOrWhiteSpace(minStockInput))
    {
        if (!int.TryParse(minStockInput, out finalMinStock) || finalMinStock < 0)
        {
            PrintError("Kritik stok seviyesi 0 veya pozitif bir sayı olmalıdır.");
            return;
        }
    }

    UpdateProductDto updateDto = new UpdateProductDto
    {
        Id = id,
        Sku = finalSku,
        Name = finalName,
        MinimumStockLevel = finalMinStock
    };

    var result = await business.Products.UpdateAsync(updateDto);
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    PrintSuccess(result.Message);
    var refreshed = await business.Products.GetByIdAsync(id);
    if (refreshed.Success && refreshed.Data is not null)
    {
        RenderProductTable(new List<ProductDto> { refreshed.Data }, "Güncel Ürün Kaydı");
    }
}

static async Task HandleDeleteProductAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- ÜRÜN SİLME ---");

    if (!TryReadPositiveInt("Silinecek Ürün ID: ", out int id))
    {
        PrintError("Geçerli bir pozitif Ürün ID girin.");
        return;
    }

    var existingResult = await business.Products.GetByIdAsync(id);
    if (!existingResult.Success)
    {
        PrintError(existingResult.Message);
        return;
    }

    RenderProductTable(new List<ProductDto> { existingResult.Data! }, "Silinecek Ürün");
    PrintWarning("Bu ürünü sildiğinizde ilişkili stok hareketleri de veritabanından silinecektir.");

    string confirm = ReadTrimmedLine("Onaylıyor musunuz? (E/H): ").ToUpperInvariant();
    if (confirm != "E")
    {
        PrintInfo("Ürün silme işlemi kullanıcı tarafından iptal edildi.");
        return;
    }

    var result = await business.Products.DeleteAsync(id);
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    PrintSuccess(result.Message);
}

static async Task HandleGetProductByIdAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- ID İLE ÜRÜN SORGULAMA ---");

    if (!TryReadPositiveInt("Ürün ID: ", out int id))
    {
        PrintError("Geçerli bir pozitif Ürün ID girin.");
        return;
    }

    var result = await business.Products.GetByIdAsync(id);
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    RenderProductTable(new List<ProductDto> { result.Data! }, $"Ürün Detayı (ID={id})");

    var movementsResult = await business.StockMovements.GetByProductIdAsync(id);
    if (movementsResult.Success && movementsResult.Data is not null && movementsResult.Data.Count > 0)
    {
        List<StockMovementDto> recentMovements = movementsResult.Data.Take(5).ToList();
        RenderMovementTable(recentMovements, "Son 5 Stok Hareketi");
    }
}

static async Task HandleListAllProductsAsync(IBusinessUnitOfWork business)
{
    var result = await business.Products.GetAllAsync();
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    RenderProductTable(result.Data!, "TÜM DEPO ÜRÜNLERİ");
}

static async Task HandleSearchProductsAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- ÜRÜN ARAMA ---");
    string keyword = ReadTrimmedLine("Aranacak kelime (SKU veya Ürün Adı): ");

    if (string.IsNullOrWhiteSpace(keyword))
    {
        PrintError("Arama kelimesi boş olamaz.");
        return;
    }

    var result = await business.Products.GetAllAsync();
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    string normalized = keyword.ToUpperInvariant();
    List<ProductDto> filtered = result.Data!
        .Where(p => p.Sku.ToUpperInvariant().Contains(normalized) ||
                    p.Name.ToUpperInvariant().Contains(normalized))
        .ToList();

    RenderProductTable(filtered, $"Arama Sonuçları: '{keyword}'");
}

static async Task HandleListLowStockProductsAsync(IBusinessUnitOfWork business)
{
    var result = await business.Products.GetLowStockAsync();
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    RenderProductTable(result.Data!, "KRİTİK STOK SEVİYESİNDEKİ ÜRÜNLER");
}

static async Task HandleRecordMovementAsync(IBusinessUnitOfWork business, MovementType movementType)
{
    string header = movementType == MovementType.StockIn ? "--- STOK GİRİŞİ (+) ---" : "--- STOK ÇIKIŞI (-) ---";
    Console.WriteLine(header);

    if (!TryReadPositiveInt("Ürün ID: ", out int productId))
    {
        PrintError("Geçerli bir pozitif Ürün ID girin.");
        return;
    }

    var productCheck = await business.Products.GetByIdAsync(productId);
    if (!productCheck.Success)
    {
        PrintError(productCheck.Message);
        return;
    }

    ProductDto targetProduct = productCheck.Data!;
    PrintInfo($"Seçilen Ürün: {targetProduct.Sku} - {targetProduct.Name} | Mevcut Stok: {targetProduct.StockQuantity}");

    if (!TryReadPositiveInt("Miktar: ", out int quantity))
    {
        PrintError("Miktar 0'dan büyük bir tam sayı olmalıdır.");
        return;
    }

    string note = ReadTrimmedLine("İrsaliye / Açıklama Notu: ");

    CreateStockMovementDto dto = new CreateStockMovementDto
    {
        ProductId = productId,
        MovementType = movementType,
        Quantity = quantity,
        Note = note
    };

    var result = await business.StockMovements.RecordMovementAsync(dto);
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    PrintSuccess(result.Message);
}

static async Task HandleBulkStockInAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- TOPLU STOK GİRİŞİ ---");
    PrintInfo("Birden fazla ürüne hızlı stok girişi yapabilirsiniz. Bitirmek için Ürün ID alanına 0 girin.");

    string commonNote = ReadTrimmedLine("Toplu Giriş Ortak Açıklaması (Örn: Tedarikçi Sevkiyatı #45): ");
    if (string.IsNullOrWhiteSpace(commonNote))
    {
        commonNote = "Toplu stok girişi";
    }

    int successCount = 0;
    int failCount = 0;

    while (true)
    {
        Console.WriteLine();
        string idInput = ReadTrimmedLine("Ürün ID (Çıkmak için 0): ");
        if (!int.TryParse(idInput, out int productId) || productId < 0)
        {
            PrintError("Geçersiz giriş. Pozitif bir ID veya bitirmek için 0 girin.");
            continue;
        }

        if (productId == 0)
        {
            break;
        }

        if (!TryReadPositiveInt($"Ürün ID={productId} için Giriş Miktarı: ", out int qty))
        {
            PrintError("Miktar pozitif bir tam sayı olmalıdır.");
            failCount++;
            continue;
        }

        CreateStockMovementDto dto = new CreateStockMovementDto
        {
            ProductId = productId,
            MovementType = MovementType.StockIn,
            Quantity = qty,
            Note = commonNote
        };

        var result = await business.StockMovements.RecordMovementAsync(dto);
        if (result.Success)
        {
            PrintSuccess(result.Message);
            successCount++;
        }
        else
        {
            PrintError(result.Message);
            failCount++;
        }
    }

    PrintInfo($"Toplu stok girişi tamamlandı. Başarılı: {successCount}, Hatalı: {failCount}");
}

static async Task HandleStockAdjustmentAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- SAYIM FARKI / HEDEF STOK DÜZELTMESİ ---");

    if (!TryReadPositiveInt("Sayımı Yapılan Ürün ID: ", out int productId))
    {
        PrintError("Geçerli bir Ürün ID girin.");
        return;
    }

    var productResult = await business.Products.GetByIdAsync(productId);
    if (!productResult.Success)
    {
        PrintError(productResult.Message);
        return;
    }

    ProductDto product = productResult.Data!;
    PrintInfo($"Ürün: {product.Sku} - {product.Name} | Sistemdeki Mevcut Stok: {product.StockQuantity}");

    if (!TryReadNonNegativeInt("Depoda Fiziksel Sayılan Gerçek Stok: ", out int countedStock))
    {
        PrintError("Sayılan stok 0 veya pozitif bir sayı olmalıdır.");
        return;
    }

    int difference = countedStock - product.StockQuantity;
    if (difference == 0)
    {
        PrintInfo("Sistem stoğu ile fiziksel sayım birebir aynı. Hareket oluşturulmadı.");
        return;
    }

    MovementType movementType = difference > 0 ? MovementType.StockIn : MovementType.StockOut;
    int adjustQty = Math.Abs(difference);

    string userNote = ReadTrimmedLine("Sayım Farkı Açıklaması: ");
    string finalNote = string.IsNullOrWhiteSpace(userNote)
        ? $"Sayım düzeltmesi (Eski: {product.StockQuantity} -> Yeni: {countedStock})"
        : $"Sayım düzeltmesi: {userNote}";

    CreateStockMovementDto dto = new CreateStockMovementDto
    {
        ProductId = productId,
        MovementType = movementType,
        Quantity = adjustQty,
        Note = finalNote
    };

    var result = await business.StockMovements.RecordMovementAsync(dto);
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    PrintSuccess(result.Message);
}

static async Task HandleGetMovementByIdAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- ID İLE STOK HAREKETİ SORGULAMA ---");

    if (!TryReadPositiveInt("Stok Hareketi ID: ", out int id))
    {
        PrintError("Geçerli bir pozitif Hareket ID girin.");
        return;
    }

    var result = await business.StockMovements.GetByIdAsync(id);
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    RenderMovementTable(new List<StockMovementDto> { result.Data! }, $"Stok Hareketi Detayı (ID={id})");
}

static async Task HandleListMovementsByProductAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- ÜRÜNE AİT STOK HAREKETLERİ ---");

    if (!TryReadPositiveInt("Ürün ID: ", out int productId))
    {
        PrintError("Geçerli bir pozitif Ürün ID girin.");
        return;
    }

    var productResult = await business.Products.GetByIdAsync(productId);
    if (!productResult.Success)
    {
        PrintError(productResult.Message);
        return;
    }

    ProductDto product = productResult.Data!;
    var movementsResult = await business.StockMovements.GetByProductIdAsync(productId);
    if (!movementsResult.Success)
    {
        PrintError(movementsResult.Message);
        return;
    }

    List<StockMovementDto> movements = movementsResult.Data!;
    RenderMovementTable(movements, $"{product.Sku} - {product.Name} Hareket Geçmişi");

    int totalIn = movements.Where(m => m.MovementType == MovementType.StockIn).Sum(m => m.Quantity);
    int totalOut = movements.Where(m => m.MovementType == MovementType.StockOut).Sum(m => m.Quantity);
    PrintInfo($"Özet -> Toplam Giriş: +{totalIn} | Toplam Çıkış: -{totalOut} | Güncel Stok: {product.StockQuantity}");
}

static async Task HandleDeleteMovementAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- STOK HAREKETİ SİLME ---");

    if (!TryReadPositiveInt("Silinecek Hareket ID: ", out int id))
    {
        PrintError("Geçerli bir pozitif Hareket ID girin.");
        return;
    }

    var existingResult = await business.StockMovements.GetByIdAsync(id);
    if (!existingResult.Success)
    {
        PrintError(existingResult.Message);
        return;
    }

    RenderMovementTable(new List<StockMovementDto> { existingResult.Data! }, "Silinecek Hareket Kaydı");
    PrintWarning("Not: Bu işlem yalnızca hareket geçmişi satırını siler, ürün stoğunu otomatik geri almaz.");

    string confirm = ReadTrimmedLine("Silmek istediğinize emin misiniz? (E/H): ").ToUpperInvariant();
    if (confirm != "E")
    {
        PrintInfo("Silme işlemi iptal edildi.");
        return;
    }

    var result = await business.StockMovements.DeleteAsync(id);
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    PrintSuccess(result.Message);
}

static async Task HandleShowWarehouseSummaryAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("====================================================================================");
    Console.WriteLine("                        DEPO GENEL DURUM ÖZETİ (DASHBOARD)                          ");
    Console.WriteLine("====================================================================================");

    var allProductsResult = await business.Products.GetAllAsync();
    if (!allProductsResult.Success)
    {
        PrintError(allProductsResult.Message);
        return;
    }

    List<ProductDto> products = allProductsResult.Data!;
    int totalProductTypes = products.Count;
    int totalStockUnits = products.Sum(p => p.StockQuantity);
    int criticalCount = products.Count(p => p.IsLowStock);
    int outOfStockCount = products.Count(p => p.StockQuantity == 0);
    int healthyCount = totalProductTypes - criticalCount;

    Console.WriteLine($"Toplam Ürün Çeşidi       : {totalProductTypes}");
    Console.WriteLine($"Depodaki Toplam Adet     : {totalStockUnits}");
    Console.WriteLine($"Sağlıklı Stoklu Ürün     : {healthyCount}");
    Console.WriteLine($"Kritik Seviyedeki Ürün   : {criticalCount}");
    Console.WriteLine($"Stoğu Tükenen Ürün (0)   : {outOfStockCount}");
    Console.WriteLine("------------------------------------------------------------------------------------");

    if (products.Count > 0)
    {
        ProductDto mostStocked = products.OrderByDescending(p => p.StockQuantity).First();
        ProductDto leastStocked = products.OrderBy(p => p.StockQuantity).First();
        Console.WriteLine($"En Yüksek Stoklu Ürün    : {mostStocked.Sku} - {mostStocked.Name} ({mostStocked.StockQuantity} adet)");
        Console.WriteLine($"En Düşük Stoklu Ürün     : {leastStocked.Sku} - {leastStocked.Name} ({leastStocked.StockQuantity} adet)");
    }

    Console.WriteLine("====================================================================================");
}

static async Task HandleSeedSampleDataAsync(IBusinessUnitOfWork business)
{
    Console.WriteLine("--- ÖRNEK DEPO VERİSİ YÜKLEME ---");

    List<CreateProductDto> sampleProducts = new List<CreateProductDto>
    {
        new CreateProductDto { Sku = "ELK-1001", Name = "Endüstriyel Barkod Okuyucu", InitialStock = 25, MinimumStockLevel = 5 },
        new CreateProductDto { Sku = "ELK-1002", Name = "Termal Etiket Yazıcı", InitialStock = 4, MinimumStockLevel = 5 },
        new CreateProductDto { Sku = "AMBL-2001", Name = "Oluklu Mukavva Koli (50x40x30)", InitialStock = 320, MinimumStockLevel = 50 },
        new CreateProductDto { Sku = "AMBL-2002", Name = "Endüstriyel Streç Film 50cm", InitialStock = 12, MinimumStockLevel = 15 },
        new CreateProductDto { Sku = "ISG-3001", Name = "Çelik Burunlu İş Ayakkabısı 42", InitialStock = 18, MinimumStockLevel = 6 },
        new CreateProductDto { Sku = "ISG-3002", Name = "Reflektörlü Depo Yeleği", InitialStock = 3, MinimumStockLevel = 10 },
        new CreateProductDto { Sku = "RAF-4001", Name = "Ağır Yük Raf Traversi 270cm", InitialStock = 40, MinimumStockLevel = 8 }
    };

    int addedCount = 0;
    foreach (CreateProductDto item in sampleProducts)
    {
        var res = await business.Products.AddAsync(item);
        if (res.Success)
        {
            PrintSuccess(res.Message);
            addedCount++;
        }
        else
        {
            PrintWarning($"Atlandı ({item.Sku}): {res.Message}");
        }
    }

    PrintInfo($"Örnek veri yükleme tamamlandı. Yeni eklenen ürün sayısı: {addedCount}");
}

static async Task HandleExportProductsToCsvAsync(IBusinessUnitOfWork business, string exportDirectory)
{
    var result = await business.Products.GetAllAsync();
    if (!result.Success)
    {
        PrintError(result.Message);
        return;
    }

    List<ProductDto> products = result.Data!;
    if (products.Count == 0)
    {
        PrintWarning("Dışa aktarılacak ürün kaydı bulunamadı.");
        return;
    }

    Directory.CreateDirectory(exportDirectory);
    string fileName = $"products_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
    string fullPath = Path.Combine(exportDirectory, fileName);

    StringBuilder sb = new StringBuilder();
    sb.AppendLine("Id;Sku;Name;StockQuantity;MinimumStockLevel;IsLowStock;CreatedAt");

    foreach (ProductDto p in products)
    {
        string safeName = p.Name.Replace(";", ",");
        sb.AppendLine(string.Format(
            CultureInfo.InvariantCulture,
            "{0};{1};{2};{3};{4};{5};{6:yyyy-MM-dd HH:mm:ss}",
            p.Id,
            p.Sku,
            safeName,
            p.StockQuantity,
            p.MinimumStockLevel,
            p.IsLowStock,
            p.CreatedAt));
    }

    await File.WriteAllTextAsync(fullPath, sb.ToString(), Encoding.UTF8);
    PrintSuccess($"Ürün listesi CSV olarak kaydedildi: {fullPath}");
}

static async Task HandleExportMovementsToCsvAsync(IBusinessUnitOfWork business, string exportDirectory)
{
    if (!TryReadPositiveInt("Hareketleri Dışa Aktarılacak Ürün ID: ", out int productId))
    {
        PrintError("Geçerli bir pozitif Ürün ID girin.");
        return;
    }

    var productResult = await business.Products.GetByIdAsync(productId);
    if (!productResult.Success)
    {
        PrintError(productResult.Message);
        return;
    }

    var movementsResult = await business.StockMovements.GetByProductIdAsync(productId);
    if (!movementsResult.Success)
    {
        PrintError(movementsResult.Message);
        return;
    }

    List<StockMovementDto> movements = movementsResult.Data!;
    if (movements.Count == 0)
    {
        PrintWarning("Bu ürüne ait dışa aktarılacak stok hareketi bulunamadı.");
        return;
    }

    Directory.CreateDirectory(exportDirectory);
    string fileName = $"movements_{productResult.Data!.Sku}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
    string fullPath = Path.Combine(exportDirectory, fileName);

    StringBuilder sb = new StringBuilder();
    sb.AppendLine("Id;ProductId;Sku;MovementType;Quantity;Note;CreatedAt");

    foreach (StockMovementDto m in movements)
    {
        string safeNote = m.Note.Replace(";", ",");
        sb.AppendLine(string.Format(
            CultureInfo.InvariantCulture,
            "{0};{1};{2};{3};{4};{5};{6:yyyy-MM-dd HH:mm:ss}",
            m.Id,
            m.ProductId,
            productResult.Data.Sku,
            m.MovementType,
            m.Quantity,
            safeNote,
            m.CreatedAt));
    }

    await File.WriteAllTextAsync(fullPath, sb.ToString(), Encoding.UTF8);
    PrintSuccess($"Stok hareketleri CSV olarak kaydedildi: {fullPath}");
}