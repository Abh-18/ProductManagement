using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using Asp.Versioning;

namespace ProductManagement.API.Controllers;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDto pagination)
    {
        var products = await _service.GetAllAsync(pagination);

        return Ok(new ApiResponse<List<ProductDto>>
        {
            Success = true,
            Message = "Products retrieved successfully.",
            Data = products
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return Ok(new ApiResponse<ProductDto>
        {
            Success = true,
            Message = "Product retrieved successfully.",
            Data = product
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var userName = User.Identity?.Name ?? "Unknown";
        var id = await _service.CreateAsync(dto, userName);

        return Ok(new ApiResponse<int>
        {
            Success = true,
            Message = "Product created successfully.",
            Data = id
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        var userName = User.Identity?.Name ?? "Unknown";
        var updated = await _service.UpdateAsync(id, dto, userName);

        if (!updated)
            return NotFound();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Product updated successfully."
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Product deleted successfully."
        });
    }
}
