using InterAdria.API.DTOs.Commands;
using InterAdria.API.DTOs.Filters;
using InterAdria.API.DTOs.Queries;
using InterAdria.API.Entities;
using InterAdria.API.Repositories;
using System.Linq.Expressions;

namespace InterAdria.API.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductQueryDto>> GetAllProductsAsync()
    {
        var products = await _repository.GetAllAsync();
        return products.Select(MapToQueryDto);
    }

    public async Task<ProductQueryDto?> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product != null ? MapToQueryDto(product) : null;
    }

    public async Task<ProductQueryDto> CreateProductAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Category = dto.Category,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CreatedAt = DateTime.UtcNow
        };

        var createdProduct = await _repository.CreateAsync(product);
        return MapToQueryDto(createdProduct);
    }

    public async Task<ProductQueryDto?> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        var existingProduct = await _repository.GetByIdAsync(id);
        if (existingProduct == null)
            return null;

        if (dto.Name != null)
            existingProduct.Name = dto.Name;

        if (dto.Category != null)
            existingProduct.Category = dto.Category;

        if (dto.Price.HasValue)
            existingProduct.Price = dto.Price.Value;

        if (dto.StockQuantity.HasValue)
            existingProduct.StockQuantity = dto.StockQuantity.Value;

        var updatedProduct = await _repository.UpdateAsync(existingProduct);
        return updatedProduct != null ? MapToQueryDto(updatedProduct) : null;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<(IEnumerable<ProductQueryDto> Items, int TotalCount, int TotalPages)> GetFilteredProductsAsync(ProductFilterDto filter)
    {
        Expression<Func<Product, bool>>? filterExpression = null;

        if (!string.IsNullOrWhiteSpace(filter.Category) || filter.MinPrice.HasValue || filter.MaxPrice.HasValue)
        {
            filterExpression = p =>
                (string.IsNullOrWhiteSpace(filter.Category) || p.Category == filter.Category) &&
                (!filter.MinPrice.HasValue || p.Price >= filter.MinPrice.Value) &&
                (!filter.MaxPrice.HasValue || p.Price <= filter.MaxPrice.Value);
        }

        Expression<Func<Product, object>>? orderByExpression = null;
        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            orderByExpression = filter.SortBy.ToLower() switch
            {
                "name" => p => p.Name,
                "price" => p => p.Price,
                "category" => p => p.Category,
                "stockquantity" => p => p.StockQuantity,
                "createdat" => p => p.CreatedAt,
                _ => p => p.Id
            };
        }

        var (items, totalCount) = await _repository.GetPagedAsync(
            filter.PageNumber,
            filter.PageSize,
            filterExpression,
            orderByExpression,
            filter.SortDescending
        );

        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);

        return (items.Select(MapToQueryDto), totalCount, totalPages);
    }

    private static ProductQueryDto MapToQueryDto(Product product)
    {
        return new ProductQueryDto
        {
            Id = product.Id,
            Name = product.Name,
            Category = product.Category,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            InStock = product.StockQuantity > 0,
            CreatedAt = product.CreatedAt
        };
    }
}
