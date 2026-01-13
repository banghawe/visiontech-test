using SimpleRestApi.DTOs;

namespace SimpleRestApi.Services;

public interface IProductService
{
    Task<PaginatedResponse<ProductDto>> GetAllAsync(PaginationParams paginationParams);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    Task<ProductDto?> UpdateAsync(int id, UpdateProductRequest request);
    Task<bool> DeleteAsync(int id);
}
