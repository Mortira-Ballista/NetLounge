using CyberClubMenu.Api.DTOs;
using CyberClubMenu.Api.Options;
using CyberClubMenu.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace CyberClubMenu.Api.Pages;

/// <summary>Публичная витрина меню клуба NetLounge: только просмотр (без админ-действий).</summary>
public class IndexModel : PageModel
{
    private readonly IProductCategoryService _categoryService;
    private readonly IProductService _productService;

    public IndexModel(
        IProductCategoryService categoryService,
        IProductService productService,
        IOptions<ClubInfoOptions> clubInfo)
    {
        _categoryService = categoryService;
        _productService = productService;
        Club = clubInfo.Value;
    }

    public ClubInfoOptions Club { get; }

    public List<ProductCategoryResponseDto> Categories { get; private set; } = new();

    public List<ProductResponseDto> Products { get; private set; } = new();

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    /// <summary>Цены для блока Highlights (вычисляются из витрины, при отсутствии — «—»).</summary>
    public string StandardPriceText { get; private set; } = "—";

    public string VipPriceText { get; private set; } = "—";

    public string NightPriceText { get; private set; } = "—";

    public async Task OnGetAsync()
    {
        Categories = await _categoryService.GetAllAsync();
        var products = await _productService.GetAllAsync();

        StandardPriceText = FormatPrice(products
            .FirstOrDefault(p => p.Name.Contains("Standard", StringComparison.OrdinalIgnoreCase)
                                 && p.Name.Contains("1 час", StringComparison.OrdinalIgnoreCase))?.Price);
        VipPriceText = FormatPrice(products
            .FirstOrDefault(p => p.Name.Contains("VIP", StringComparison.OrdinalIgnoreCase)
                                 && p.Name.Contains("1 час", StringComparison.OrdinalIgnoreCase)
                                 && !p.Name.Contains("ночной", StringComparison.OrdinalIgnoreCase))?.Price);
        NightPriceText = FormatPrice(products
            .FirstOrDefault(p => p.Name.Contains("ночной", StringComparison.OrdinalIgnoreCase))?.Price);

        Products = CategoryId is > 0
            ? products.Where(p => p.CategoryId == CategoryId).ToList()
            : products;
    }

    private static string FormatPrice(decimal? price) =>
        price is null ? "—" : $"{price.Value:0.##} ₽";
}
