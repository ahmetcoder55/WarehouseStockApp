using Microsoft.EntityFrameworkCore;
using WarehouseStockApp.DataAccess.Abstract.Repositories;
using WarehouseStockApp.DataAccess.Data.Context;
using WarehouseStockApp.Entities.Models;

namespace WarehouseStockApp.DataAccess.Concrete.Repositories
{
    public class EfStockMovementDal : GenericRepository<StockMovement, WarehouseDbContext>,
    IStockMovementDal
    {
        public EfStockMovementDal(WarehouseDbContext context) : base(context)
        {
        }

        public async Task<List<StockMovement>> GetByProductIdAsync(int productId)
        {
            return await _context.StockMovements
            .AsNoTracking()
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
        }
    }
}