using WarehouseStockApp.DataAccess.Abstract.Repositories;
using WarehouseStockApp.DataAccess.Abstract.UnitOfWorks;
using WarehouseStockApp.DataAccess.Data.Context;

namespace WarehouseStockApp.DataAccess.Concrete.UnitOfWorks
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly WarehouseDbContext _context;
        private readonly IProductDal _productDal;
        private readonly IStockMovementDal _stockMovementDal;

        public EfUnitOfWork(WarehouseDbContext context, IProductDal productDal, IStockMovementDal stockMovementDal)
        {
            _context = context;
            _productDal = productDal;
            _stockMovementDal = stockMovementDal;
        }

        public IProductDal Products => _productDal;

        public IStockMovementDal StockMovements => _stockMovementDal;

        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}