using CyberClubMenu.Api.DTOs;
using CyberClubMenu.Api.Exceptions;
using CyberClubMenu.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CyberClubMenu.Api.Pages;

/// <summary>Админ-панель: CRUD категорий и товаров (скрыта от гостей).</summary>
public class AdminModel : PageModel
{
    private readonly IProductCategoryService _categoryService;
    private readonly IProductService _productService;

    public AdminModel(IProductCategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public List<ProductCategoryResponseDto> Categories { get; private set; } = new();

    public List<ProductResponseDto> Products { get; private set; } = new();

    [TempData]
    public string? Message { get; set; }

    [TempData]
    public string? Error { get; set; }

    public async Task OnGetAsync()
    {
        Categories = await _categoryService.GetAllAsync();
        Products = await _productService.GetAllAsync();
    }

    /// <summary>Добавить категорию.</summary>
    public async Task<IActionResult> OnPostCreateCategoryAsync(string name, string? description)
    {
        try
        {
            await _categoryService.CreateAsync(new ProductCategoryCreateDto
            {
                Name = name,
                Description = description
            });
            Message = $"Категория «{name}» добавлена.";
        }
        catch (BusinessRuleException ex)
        {
            Error = ex.Message;
        }

        return RedirectToPage();
    }

    /// <summary>Добавить товар.</summary>
    public async Task<IActionResult> OnPostCreateProductAsync(
        string name, string description, decimal price, int categoryId)
    {
        try
        {
            await _productService.CreateAsync(new ProductCreateDto
            {
                Name = name,
                Description = description,
                Price = price,
                CategoryId = categoryId
            });
            Message = $"Товар «{name}» добавлен.";
        }
        catch (BusinessRuleException ex)
        {
            Error = ex.Message;
        }

        return RedirectToPage();
    }

    /// <summary>Удалить товар.</summary>
    public async Task<IActionResult> OnPostDeleteProductAsync(int id)
    {
        try
        {
            await _productService.DeleteAsync(id);
            Message = "Товар удалён.";
        }
        catch (NotFoundException)
        {
            Error = "Товар не найден.";
        }

        return RedirectToPage();
    }

    /// <summary>Удалить категорию (только пустую).</summary>
    public async Task<IActionResult> OnPostDeleteCategoryAsync(int id)
    {
        try
        {
            await _categoryService.DeleteAsync(id);
            Message = "Категория удалена.";
        }
        catch (BusinessRuleException ex)
        {
            Error = ex.Message;
        }
        catch (NotFoundException)
        {
            Error = "Категория не найдена.";
        }

        return RedirectToPage();
    }
}
