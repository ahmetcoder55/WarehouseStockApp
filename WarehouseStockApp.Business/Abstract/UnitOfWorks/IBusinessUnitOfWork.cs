using WarehouseStockApp.Business.Abstract.Services;

namespace   WarehouseStockApp.Business.Abstract.UnitOfWorks;

public interface IBusinessUnitOfWork
{
    IProductService Products {get;}

    IStockMovementService StockMovements {get;}
}