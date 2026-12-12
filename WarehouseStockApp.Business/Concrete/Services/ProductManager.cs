using WarehouseStockApp.Business.Abstract.Services;
using WarehouseStockApp.Business.Concrete.DTOs;
using WarehouseStockApp.DataAccess.Abstract.UnitOfWorks;
using WarehouseStockApp.Entities.Models;
using WarehouseStockApp.Entities.Results;

namespace WarehouseStockApp.Business.Concrete.Services;

public class ProductManager : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductManager(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IDataResult<ProductDto>> AddAsync(CreateProductDto dto)
    {
        string sku = dto.Sku.Trim().ToUpperInvariant();
        string name = dto.Name.Trim();

        if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(name))
            return DataResult<ProductDto>.Fail("SKU ve ürün adı boş olamaz.");

        if (dto.InitialStock < 0 || dto.MinimumStockLevel < 0)
            return DataResult<ProductDto>.Fail("Stok ve kritik stok değeri negatif olamaz.");

        Product? existing = await _unitOfWork.Products.GetAsync(p => p.Sku == sku);
        if (existing is not null)
            return DataResult<ProductDto>.Fail($"'{sku}' SKU koduna sahip ürün zaten mevcut.");

        Product product = new Product
        {
            Sku = sku,
            Name = name,
            StockQuantity = dto.InitialStock,
            MinimumStockLevel = dto.MinimumStockLevel
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        if (dto.InitialStock > 0)
        {
            StockMovement initialMovement = new StockMovement
            {
                ProductId = product.Id,
                MovementType = MovementType.StockIn,
                Quantity = dto.InitialStock,
                Note = "Açılış stoğu"
            };

            await _unitOfWork.StockMovements.AddAsync(initialMovement);
            await _unitOfWork.SaveChangesAsync();
        }

        ProductDto resultDto = new ProductDto
        {
            Id = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            StockQuantity = product.StockQuantity,
            MinimumStockLevel = product.MinimumStockLevel,
            IsLowStock = product.StockQuantity <= product.MinimumStockLevel,
            CreatedAt = product.CreatedAt
        };

        return DataResult<ProductDto>.Ok(resultDto, $"'{product.Name}' depoya eklendi.");
    }

    public async Task<IDataResult<List<ProductDto>>> GetAllAsync()
    {
        List<Product> list = await _unitOfWork.Products.GetAllAsync();
        List<Product> ordered = list.OrderBy(p => p.Id).ToList();

        List<ProductDto> dtoList = new List<ProductDto>();
        foreach (Product p in ordered)
        {
            dtoList.Add(new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                StockQuantity = p.StockQuantity,
                MinimumStockLevel = p.MinimumStockLevel,
                IsLowStock = p.StockQuantity <= p.MinimumStockLevel,
                CreatedAt = p.CreatedAt
            });
        }

        return DataResult<List<ProductDto>>.Ok(dtoList);
    }

    public async Task<IDataResult<List<ProductDto>>> GetLowStockAsync()
    {
        List<Product> list = await _unitOfWork.Products.GetLowStockProductsAsync();

        List<ProductDto> dtoList = new List<ProductDto>();
        foreach (Product p in list)
        {
            dtoList.Add(new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                StockQuantity = p.StockQuantity,
                MinimumStockLevel = p.MinimumStockLevel,
                IsLowStock = p.StockQuantity <= p.MinimumStockLevel,
                CreatedAt = p.CreatedAt
            });
        }

        return DataResult<List<ProductDto>>.Ok(dtoList);
    }

    public async Task<IDataResult<ProductDto>> GetByIdAsync(int id)
    {
        Product? product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product is null)
            return DataResult<ProductDto>.Fail($"ID={id} olan ürün bulunamadı.");

        ProductDto dto = new ProductDto
        {
            Id = product.Id,
            Sku = product.Sku,
            Name = product.Name,
            StockQuantity = product.StockQuantity,
            MinimumStockLevel = product.MinimumStockLevel,
            IsLowStock = product.StockQuantity <= product.MinimumStockLevel,
            CreatedAt = product.CreatedAt
        };

        return DataResult<ProductDto>.Ok(dto);
    }
}
