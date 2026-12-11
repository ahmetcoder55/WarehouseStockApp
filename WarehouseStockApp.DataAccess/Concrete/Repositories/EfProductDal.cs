using Microsoft.EntityFrameworkCore;
using WarehouseStockApp.DataAccess.Abstract.Repositories;
using WarehouseStockApp.DataAccess.Data.Context;
using WarehouseStockApp.Entities.Models;

namespace WarehouseStockApp.DataAccess.Concrete.Repositories
{
    public class EfProductDal : GenericRepository<Product, WarehouseDbContext>
    , IProductDal
    {
        public EfProductDal(WarehouseDbContext context) : base(context)
        {
        }

        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            return await _context.Products
            .AsNoTracking()
            .Where(p => p.StockQuantity <= p.MinimumStockLevel)
            .OrderBy(p => p.StockQuantity)
            .ToListAsync();
        }
    }
}