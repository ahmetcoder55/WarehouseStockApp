using WarehouseStockApp.DataAccess.Abstract.Repositories;

namespace WarehouseStockApp.DataAccess.Abstract.UnitOfWorks
{
    public interface IUnitOfWork:IAsyncDisposable
    {
        IProductDal Products {get;}

        IStockMovementDal StockMovement {get;}

        Task<int> SaveChangesAsync();
    }
}