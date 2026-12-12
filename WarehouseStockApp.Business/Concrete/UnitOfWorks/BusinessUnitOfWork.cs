using WarehouseStockApp.Business.Abstract.Services;
using WarehouseStockApp.Business.Abstract.UnitOfWorks;

namespace WarehouseStockApp.Business.Concrete.UnitOfWorks;

public class BusinessUnitOfWork : IBusinessUnitOfWork
{
    private readonly IProductService _productService;
    private readonly IStockMovementService _stockMovementService;

    public BusinessUnitOfWork(IProductService productService, IStockMovementService stockMovementService)
    {
        _productService = productService;
        _stockMovementService = stockMovementService;
    }

    public IProductService Products => _productService;

    public IStockMovementService StockMovements => _stockMovementService;
}