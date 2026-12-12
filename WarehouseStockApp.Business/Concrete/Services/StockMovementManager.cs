using WarehouseStockApp.Business.Abstract.Services;
using WarehouseStockApp.Business.Concrete.DTOs;
using WarehouseStockApp.DataAccess.Abstract.UnitOfWorks;
using WarehouseStockApp.Entities.Models;
using WarehouseStockApp.Entities.Results;

namespace WarehouseStockApp.Business.Services;

public class StockMovementManager : IStockMovementService
{
    private readonly IUnitOfWork _unitOfWork;

    public StockMovementManager(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IResult> RecordMovementAsync(CreateStockMovementDto dto)
    {
        if (dto.Quantity <= 0)
            return Result.Fail("Hareket miktarı sıfırdan büyük olmalıdır.");

        Product? product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product is null)
            return Result.Fail($"ID={dto.ProductId} olan ürün bulunamadı.");

        if (dto.MovementType == MovementType.StockOut && product.StockQuantity < dto.Quantity)
            return Result.Fail($"Yetersiz stok! Mevcut: {product.StockQuantity}, İstenen çıkış: {dto.Quantity}.");

        product.StockQuantity += dto.MovementType == MovementType.StockIn ? dto.Quantity : -dto.Quantity;
        _unitOfWork.Products.Update(product);

        StockMovement movement = new StockMovement
        {
            ProductId = dto.ProductId,
            MovementType = dto.MovementType,
            Quantity = dto.Quantity,
            Note = string.IsNullOrWhiteSpace(dto.Note) ? "-" : dto.Note.Trim()
        };

        await _unitOfWork.StockMovements.AddAsync(movement);
        await _unitOfWork.SaveChangesAsync();

        string actionText = dto.MovementType == MovementType.StockIn ? "Stok girişi" : "Stok çıkışı";
        return Result.Ok($"{actionText} tamamlandı. Güncel stok ({product.Name}): {product.StockQuantity}");
    }

    public async Task<IDataResult<StockMovementDto>> GetByIdAsync(int id)
    {
        StockMovement? movement = await _unitOfWork.StockMovements.GetByIdAsync(id);
        if (movement is null)
            return DataResult<StockMovementDto>.Fail($"ID={id} olan stok hareketi bulunamadı.");

        StockMovementDto dto = new StockMovementDto
        {
            Id = movement.Id,
            ProductId = movement.ProductId,
            MovementType = movement.MovementType,
            Quantity = movement.Quantity,
            Note = movement.Note,
            CreatedAt = movement.CreatedAt
        };

        return DataResult<StockMovementDto>.Ok(dto);
    }

    public async Task<IDataResult<List<StockMovementDto>>> GetByProductIdAsync(int productId)
    {
        List<StockMovement> list = await _unitOfWork.StockMovements.GetByProductIdAsync(productId);

        List<StockMovementDto> dtoList = new List<StockMovementDto>();
        foreach (StockMovement m in list)
        {
            dtoList.Add(new StockMovementDto
            {
                Id = m.Id,
                ProductId = m.ProductId,
                MovementType = m.MovementType,
                Quantity = m.Quantity,
                Note = m.Note,
                CreatedAt = m.CreatedAt
            });
        }

        return DataResult<List<StockMovementDto>>.Ok(dtoList);
    }

    public async Task<IResult> DeleteAsync(int id)
    {
        if (id <= 0)
            return Result.Fail("Geçersiz hareket ID.");

        StockMovement? movement = await _unitOfWork.StockMovements.GetByIdAsync(id);
        if (movement is null)
            return Result.Fail($"ID={id} olan stok hareketi bulunamadı.");

        _unitOfWork.StockMovements.Delete(movement);
        await _unitOfWork.SaveChangesAsync();

        return Result.Ok($"Stok hareketi (ID={id}) silindi.");
    }
}