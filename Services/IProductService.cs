using ProductApi.DTOs;

namespace ProductApi.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync(string? category, decimal? minPrice, decimal? maxPrice);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateProductDto dto);
    Task<bool> UpdateAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteAsync(int id);
}