namespace WarehouseStockApp.Business.Concrete.DTOs;
public class CreateProductDto
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int InitialStock { get; set; }
    public int MinimumStockLevel { get; set; } = 5;
}
