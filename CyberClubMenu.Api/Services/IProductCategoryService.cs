using CyberClubMenu.Api.DTOs;

namespace CyberClubMenu.Api.Services;

public interface IProductCategoryService
{
    Task<List<ProductCategoryResponseDto>> GetAllAsync();

    Task<ProductCategoryResponseDto> GetByIdAsync(int id);

    Task<ProductCategoryResponseDto> CreateAsync(ProductCategoryCreateDto dto);

    Task<ProductCategoryResponseDto> UpdateAsync(int id, ProductCategoryUpdateDto dto);

    Task DeleteAsync(int id);
}
