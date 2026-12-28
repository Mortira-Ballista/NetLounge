using CyberClubMenu.Api.DTOs;
using CyberClubMenu.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CyberClubMenu.Api.Controllers;

[ApiController]
[Route("api/product-categories")]
public class ProductCategoriesController : ControllerBase
{
    private readonly IProductCategoryService _categoryService;

    public ProductCategoriesController(IProductCategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>Получить список всех категорий.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProductCategoryResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductCategoryResponseDto>>> GetAll()
    {
        return Ok(await _categoryService.GetAllAsync());
    }

    /// <summary>Получить категорию по идентификатору.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductCategoryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductCategoryResponseDto>> GetById(int id)
    {
        return Ok(await _categoryService.GetByIdAsync(id));
    }

    /// <summary>Создать новую категорию.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductCategoryResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductCategoryResponseDto>> Create([FromBody] ProductCategoryCreateDto dto)
    {
        var created = await _categoryService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Полностью обновить категорию.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductCategoryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductCategoryResponseDto>> Update(int id, [FromBody] ProductCategoryUpdateDto dto)
    {
        return Ok(await _categoryService.UpdateAsync(id, dto));
    }

    /// <summary>Удалить категорию (нельзя удалить категорию с привязанными товарами).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);
        return NoContent();
    }
}
