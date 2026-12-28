using CyberClubMenu.Api.Data;
using CyberClubMenu.Api.DTOs;
using CyberClubMenu.Api.Entities;
using CyberClubMenu.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CyberClubMenu.Api.Services;

/// <summary>
/// Сервис категорий товаров. Работает с AppDbContext напрямую (без Repository).
/// </summary>
public class ProductCategoryService : IProductCategoryService
{
    private readonly AppDbContext _db;

    public ProductCategoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductCategoryResponseDto>> GetAllAsync()
    {
        return await _db.ProductCategories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => new ProductCategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ProductsCount = c.Products.Count
            })
            .ToListAsync();
    }

    public async Task<ProductCategoryResponseDto> GetByIdAsync(int id)
    {
        var category = await _db.ProductCategories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ProductCategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ProductsCount = c.Products.Count
            })
            .FirstOrDefaultAsync();

        return category ?? throw new NotFoundException($"Категория с id={id} не найдена.");
    }

    public async Task<ProductCategoryResponseDto> CreateAsync(ProductCategoryCreateDto dto)
    {
        var name = dto.Name.Trim();
        await EnsureNameUniqueAsync(name);

        var category = new ProductCategory
        {
            Name = name,
            Description = dto.Description?.Trim()
        };

        _db.ProductCategories.Add(category);
        await _db.SaveChangesAsync();

        return Map(category, 0);
    }

    public async Task<ProductCategoryResponseDto> UpdateAsync(int id, ProductCategoryUpdateDto dto)
    {
        var category = await _db.ProductCategories.FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new NotFoundException($"Категория с id={id} не найдена.");

        var name = dto.Name.Trim();
        await EnsureNameUniqueAsync(name, excludeId: id);

        category.Name = name;
        category.Description = dto.Description?.Trim();
        await _db.SaveChangesAsync();

        var productsCount = await _db.Products.CountAsync(p => p.CategoryId == id);
        return Map(category, productsCount);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _db.ProductCategories.FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new NotFoundException($"Категория с id={id} не найдена.");

        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
        {
            throw new BusinessRuleException(
                $"Нельзя удалить категорию '{category.Name}': к ней привязаны товары. Сначала переместите или удалите товары категории.");
        }

        _db.ProductCategories.Remove(category);
        await _db.SaveChangesAsync();
    }

    private static ProductCategoryResponseDto Map(ProductCategory category, int productsCount) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description,
        ProductsCount = productsCount
    };

    private async Task EnsureNameUniqueAsync(string name, int? excludeId = null)
    {
        // Сравнение без учёта регистра выполняется на стороне .NET: ToLower() не транслируется в SQLite.
        var existingNames = await _db.ProductCategories
            .Where(c => excludeId == null || c.Id != excludeId)
            .Select(c => c.Name)
            .ToListAsync();

        var exists = existingNames.Any(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));

        if (exists)
        {
            throw new BusinessRuleException($"Категория с названием '{name}' уже существует.");
        }
    }
}
