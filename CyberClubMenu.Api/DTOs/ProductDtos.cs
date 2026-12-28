using System.ComponentModel.DataAnnotations;

namespace CyberClubMenu.Api.DTOs;

/// <summary>Модель запроса на создание товара.</summary>
public class ProductCreateDto
{
    [Required(ErrorMessage = "Название товара обязательно.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 100 символов.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Описание товара обязательно.")]
    [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов.")]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Цена должна быть в диапазоне от 0.01 до 1 000 000.")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId должен быть положительным числом.")]
    public int CategoryId { get; set; }
}

/// <summary>Модель запроса на полное обновление товара.</summary>
public class ProductUpdateDto
{
    [Required(ErrorMessage = "Название товара обязательно.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 100 символов.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Описание товара обязательно.")]
    [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов.")]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Цена должна быть в диапазоне от 0.01 до 1 000 000.")]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "CategoryId должен быть положительным числом.")]
    public int CategoryId { get; set; }
}

/// <summary>Модель ответа с данными товара.</summary>
public class ProductResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    /// <summary>Название категории товара.</summary>
    public string CategoryName { get; set; } = string.Empty;
}
