using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using ProductManagement.Application.Configurations;
using ProductManagement.Application.DTOs;
using ProductManagement.Infrastructure.Data;
using ProductManagement.Infrastructure.Identity;
using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using System;

namespace ProductManagement.Tests;

public class AuthServiceTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly ApplicationDbContext _dbContext;
    private readonly IOptions<JwtSettings> _jwtSettings;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        // Mock UserManager
        var store = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(store.Object, null, null, null, null, null, null, null, null);

        // Setup InMemory DB
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _dbContext = new ApplicationDbContext(options);

        // Setup JwtSettings
        var jwtSettings = new JwtSettings
        {
            Key = "ThisIsMySuperSecretKeyForJwtAuthentication2026",
            Issuer = "ProductManagementAPI",
            Audience = "ProductManagementClient",
            DurationInMinutes = 30
        };
        _jwtSettings = Options.Create(jwtSettings);

        _authService = new AuthService(_userManagerMock.Object, _jwtSettings, _dbContext);
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnSuccess_WhenUserIsCreated()
    {
        // Arrange
        var registerDto = new RegisterDto { Email = "test@example.com", Password = "Password123!" };
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _authService.RegisterAsync(registerDto);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnFailure_WhenCreationFails()
    {
        // Arrange
        var registerDto = new RegisterDto { Email = "test@example.com", Password = "Password123!" };
        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerDto.Password))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Email already exists." }));

        // Act
        var result = await _authService.RegisterAsync(registerDto);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnFailure_WhenUserDoesNotExist()
    {
        // Arrange
        var loginDto = new LoginDto { Email = "nonexistent@example.com", Password = "Password123!" };
        _userManagerMock.Setup(x => x.FindByEmailAsync(loginDto.Email))
            .ReturnsAsync((ApplicationUser)null!);

        // Act
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        result.Should().BeNull();
    }
}
