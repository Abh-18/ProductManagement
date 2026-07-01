using AutoMapper;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public ProductService(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ProductDto>> GetAllAsync(PaginationDto pagination)
    {
        var products = await _repository.GetAllAsync(
            pagination.PageNumber,
            pagination.PageSize);

        return _mapper.Map<List<ProductDto>>(products);
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return null;

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<int> CreateAsync(CreateProductDto dto, string userName)
    {
        var product = _mapper.Map<Product>(dto);

        product.CreatedBy = userName;
        product.CreatedOn = DateTime.UtcNow;

        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();

        return product.Id;
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto, string userName)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        product.ProductName = dto.ProductName;
        product.ModifiedBy = userName;
        product.ModifiedOn = DateTime.UtcNow;

        await _repository.UpdateAsync(product);
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        await _repository.DeleteAsync(product);
        await _repository.SaveChangesAsync();

        return true;
    }
}