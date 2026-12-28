namespace CyberClubMenu.Api.Entities;

/// <summary>
/// Категория товаров меню/витрины компьютерного клуба (например, «Энергетики», «Игровые пакеты»).
/// </summary>
public class ProductCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Описание категории (необязательно).</summary>
    public string? Description { get; set; }

    /// <summary>Товары, относящиеся к категории.</summary>
    public List<Product> Products { get; set; } = new();
}
