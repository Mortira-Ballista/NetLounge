namespace CyberClubMenu.Api.Entities;

/// <summary>
/// Товар меню/витрины клуба: напиток, снек, горячая закуска или игровой пакет.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Цена в рублях.</summary>
    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public ProductCategory? Category { get; set; }
}
