using System.ComponentModel.DataAnnotations;

namespace CyberClubMenu.Api.DTOs;

/// <summary>Модель запроса на создание категории.</summary>
public class ProductCategoryCreateDto
{
    [Required(ErrorMessage = "Название категории обязательно.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 100 символов.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов.")]
    public string? Description { get; set; }
}

/// <summary>Модель запроса на полное обновление категории.</summary>
public class ProductCategoryUpdateDto
{
    [Required(ErrorMessage = "Название категории обязательно.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 100 символов.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов.")]
    public string? Description { get; set; }
}

/// <summary>Модель ответа с данными категории.</summary>
public class ProductCategoryResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>Количество товаров в категории.</summary>
    public int ProductsCount { get; set; }
}
