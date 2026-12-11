using WarehouseStockApp.Entities.Models;

namespace WarehouseStockApp.DataAccess.Abstract.Repositories
{
    public interface IStockMovementDal : IGenericRepository<StockMovement>
    {
        Task<List<StockMovement>> GetByProductIdAsync(int productId);
    }
}