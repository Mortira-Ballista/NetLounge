using CyberClubMenu.Api.Data;
using CyberClubMenu.Api.DTOs;
using CyberClubMenu.Api.Entities;
using CyberClubMenu.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CyberClubMenu.Api.Services;

/// <summary>
/// Сервис товаров. Работает с AppDbContext напрямую (без Repository).
/// </summary>
public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        return await _db.Products
            .AsNoTracking()
            .OrderBy(p => p.CategoryId)
            .ThenBy(p => p.Id)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.Name
            })
            .ToListAsync();
    }

    public async Task<ProductResponseDto> GetByIdAsync(int id)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category!.Name
            })
            .FirstOrDefaultAsync();

        return product ?? throw new NotFoundException($"Товар с id={id} не найден.");
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
    {
        var category = await GetCategoryOrThrowAsync(dto.CategoryId);

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        product.Category = category;
        return Map(product);
    }

    public async Task<ProductResponseDto> UpdateAsync(int id, ProductUpdateDto dto)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new NotFoundException($"Товар с id={id} не найден.");

        var category = await GetCategoryOrThrowAsync(dto.CategoryId);

        product.Name = dto.Name.Trim();
        product.Description = dto.Description.Trim();
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;
        await _db.SaveChangesAsync();

        product.Category = category;
        return Map(product);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new NotFoundException($"Товар с id={id} не найден.");

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
    }

    private async Task<ProductCategory> GetCategoryOrThrowAsync(int categoryId)
    {
        return await _db.ProductCategories.FirstOrDefaultAsync(c => c.Id == categoryId)
            ?? throw new BusinessRuleException($"Категория с CategoryId={categoryId} не существует.");
    }

    private static ProductResponseDto Map(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name ?? string.Empty
    };
}
