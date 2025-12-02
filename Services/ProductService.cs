using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _ctx;

    public ProductService(AppDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<ProductDto>> GetAllAsync(string? category, decimal? minPrice, decimal? maxPrice)
    {
        var query = _ctx.Products.AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(p => p.Category == category);

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        return await query
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CreatedAt = p.CreatedAt,
                InStock = p.StockQuantity > 0
            })
            .ToListAsync();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var p = await _ctx.Products.FindAsync(id);
        if (p == null) return null;

        return new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Category = p.Category,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            CreatedAt = p.CreatedAt,
            InStock = p.StockQuantity > 0
        };
    }

    public async Task<int> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Category = dto.Category,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.Products.Add(product);
        await _ctx.SaveChangesAsync();
        return product.Id;
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        var p = await _ctx.Products.FindAsync(id);
        if (p == null) return false;

        p.Name = dto.Name;
        p.Category = dto.Category;
        p.Price = dto.Price;
        p.StockQuantity = dto.StockQuantity;

        await _ctx.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var p = await _ctx.Products.FindAsync(id);
        if (p == null) return false;

        _ctx.Products.Remove(p);
        await _ctx.SaveChangesAsync();
        return true;
    }
}