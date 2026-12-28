using CyberClubMenu.Api.DTOs;

namespace CyberClubMenu.Api.Services;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync();

    Task<ProductResponseDto> GetByIdAsync(int id);

    Task<ProductResponseDto> CreateAsync(ProductCreateDto dto);

    Task<ProductResponseDto> UpdateAsync(int id, ProductUpdateDto dto);

    Task DeleteAsync(int id);
}
