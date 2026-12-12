using WarehouseStockApp.Entities.Models;

namespace WarehouseStockApp.Business.Concrete.DTOs;

public class CreateStockMovementDto
{
    public int ProductId { get; set; }
    public MovementType MovementType { get; set; }
    public int Quantity { get; set; }
    public string Note { get; set; } = string.Empty;
}
