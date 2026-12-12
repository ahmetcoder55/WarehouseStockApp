using WarehouseStockApp.DataAccess.Abstract.Repositories;

namespace WarehouseStockApp.DataAccess.Abstract.UnitOfWorks
{
    public interface IUnitOfWork:IAsyncDisposable
    {
        IProductDal Products {get;}

        IStockMovementDal StockMovements {get;}

        Task<int> SaveChangesAsync();
    }
}