namespace WarehouseStockApp.Business.Concrete.DTOs;

public class UpdateProductDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int MinimumStockLevel { get; set; }
}
