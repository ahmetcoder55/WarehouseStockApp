using WarehouseStockApp.Business.Concrete.DTOs;
using WarehouseStockApp.Entities.Results;

namespace WarehouseStockApp.Business.Abstract.Services;
public interface IProductService
{
    Task<IDataResult<ProductDto>> AddAsync(CreateProductDto dto);
    Task<IResult> UpdateAsync(UpdateProductDto dto);
    Task<IResult> DeleteAsync(int id);
    Task<IDataResult<List<ProductDto>>> GetAllAsync();
    Task<IDataResult<List<ProductDto>>> GetLowStockAsync();
    Task<IDataResult<ProductDto>> GetByIdAsync(int id);
}
