using WarehouseStockApp.Entities.Models;

namespace WarehouseStockApp.DataAccess.Abstract.Repositories
{
    public interface IProductDal : IGenericRepository<Product>
    {
        Task<List<Product>> GetLowStockProductsAsync();
    }
}