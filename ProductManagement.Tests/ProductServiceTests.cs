using AutoMapper;
using FluentAssertions;
using Moq;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Application.Mapping;
using ProductManagement.Application.Services;
using ProductManagement.Domain.Entities;
using Xunit;

namespace ProductManagement.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository;
    private readonly IMapper _mapper;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repository = new Mock<IProductRepository>();

        var mapperMock = new Mock<IMapper>();
        
        mapperMock.Setup(m => m.Map<List<ProductDto>>(It.IsAny<List<Product>>()))
            .Returns(new List<ProductDto> { new ProductDto { Id = 1, ProductName = "Laptop" } });

        mapperMock.Setup(m => m.Map<Product>(It.IsAny<CreateProductDto>()))
            .Returns(new Product { Id = 1, ProductName = "Keyboard" });
            
        _mapper = mapperMock.Object;

        _service = new ProductService(
            _repository.Object,
            _mapper);
    }

    [Fact]
    public async Task GetAllAsync_Should_Return_All_Products()
    {
        var products = new List<Product>
        {
            new()
            {
                Id = 1,
                ProductName = "Laptop"
            }
        };

        _repository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(products);

        var result = await _service.GetAllAsync(
            new PaginationDto());

        result.Should().HaveCount(1);

        result.First().ProductName.Should().Be("Laptop");
    }

    [Fact]
    public async Task CreateAsync_Should_Save_Product()
    {
        var dto = new CreateProductDto
        {
            ProductName = "Keyboard"
        };

        _repository
            .Setup(x => x.AddAsync(It.IsAny<Product>()))
            .Returns(Task.CompletedTask);

        _repository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var id = await _service.CreateAsync(dto, "TestUser");

        _repository.Verify(
            x => x.AddAsync(It.IsAny<Product>()),
            Times.Once);

        _repository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_Should_Return_True()
    {
        var product = new Product
        {
            Id = 1,
            ProductName = "Laptop"
        };

        _repository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        var result = await _service.DeleteAsync(1);

        result.Should().BeTrue();
    }
}
