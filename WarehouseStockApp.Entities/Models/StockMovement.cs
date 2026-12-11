using WarehouseStockApp.Entities.Models.Abstract;

namespace WarehouseStockApp.Entities.Models
{
    public class StockMovement:IEntity
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public MovementType MovementType { get; set; }
    public int Quantity { get; set; }
    public string Note { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
}