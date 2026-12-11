using WarehouseStockApp.Entities.Models.Abstract;

namespace WarehouseStockApp.Entities.Models
{
    public class Product:IEntity
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public int MinimumStockLevel { get; set; } = 5;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StockMovement> Movements { get; set; } = new List<StockMovement>();
}
}