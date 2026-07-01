using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(PaginationDto pagination);

    Task<ProductDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateProductDto dto, string userName);

    Task<bool> UpdateAsync(int id, UpdateProductDto dto, string userName);

    Task<bool> DeleteAsync(int id);
}
