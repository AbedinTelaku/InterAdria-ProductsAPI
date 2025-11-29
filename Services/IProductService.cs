using InterAdria.API.DTOs.Commands;
using InterAdria.API.DTOs.Filters;
using InterAdria.API.DTOs.Queries;

namespace InterAdria.API.Services;

public interface IProductService
{
    Task<IEnumerable<ProductQueryDto>> GetAllProductsAsync();
    Task<ProductQueryDto?> GetProductByIdAsync(int id);
    Task<ProductQueryDto> CreateProductAsync(CreateProductDto dto);
    Task<ProductQueryDto?> UpdateProductAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteProductAsync(int id);
    Task<(IEnumerable<ProductQueryDto> Items, int TotalCount, int TotalPages)> GetFilteredProductsAsync(ProductFilterDto filter);
}
