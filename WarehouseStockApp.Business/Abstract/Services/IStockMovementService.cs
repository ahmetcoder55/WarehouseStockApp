using WarehouseStockApp.Business.Concrete.DTOs;
using WarehouseStockApp.Entities.Results;

namespace WarehouseStockApp.Business.Abstract.Services;

public interface IStockMovementService
{
    Task<IResult> RecordMovementAsync(CreateStockMovementDto dto);
    Task<IDataResult<List<StockMovementDto>>> GetByProductIdAsync(int productId);
}