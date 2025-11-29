using InterAdria.API.Entities;
using System.Linq.Expressions;

namespace InterAdria.API.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
    Task<Product?> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<Product, bool>>? filter = null,
        Expression<Func<Product, object>>? orderBy = null,
        bool orderByDescending = false
    );
}
