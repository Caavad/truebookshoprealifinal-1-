using AutoMapper;
using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services;
using backend.Services.Interfaces;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace backend.tests.Services;

public class AuthServiceTests : IDisposable
{
    private readonly BookShopDbContext _context;
    private readonly AuthService _authService;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public AuthServiceTests()
    {
        var options = new DbContextOptionsBuilder<BookShopDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new BookShopDbContext(options);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<backend.Mappings.MappingProfile>();
        });
        _mapper = config.CreateMapper();

        _userService = new UserService(_context, _mapper);

        var configurationData = new Dictionary<string, string>
        {
            {"JwtSettings:SecretKey", "YourSuperSecretKeyThatIsAtLeast32CharactersLong!"},
            {"JwtSettings:Issuer", "BookShop"},
            {"JwtSettings:Audience", "BookShopUsers"},
            {"JwtSettings:ExpiryHours", "24"}
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configurationData!)
            .Build();

        _authService = new AuthService(_userService, _mapper, _configuration);

        SeedTestData();
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnAuthResponse()
    {

        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "password123"
        };

        var result = await _authService.LoginAsync(loginDto);


        result.Should().NotBeNull();
        result.Token.Should().NotBeNullOrEmpty();
        result.User.Email.Should().Be("test@example.com");
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidCredentials_ShouldThrowUnauthorizedAccessException()
    {
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "wrongpassword"
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _authService.LoginAsync(loginDto));
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_ShouldReturnAuthResponse()
    {
        var createUserDto = new CreateUserDto
        {
            Email = "newuser@example.com",
            Username = "newuser",
            FirstName = "New",
            LastName = "User",
            Password = "password123"
        };

        var result = await _authService.RegisterAsync(createUserDto);


        result.Should().NotBeNull();
        result.Token.Should().NotBeNullOrEmpty();
        result.User.Email.Should().Be("newuser@example.com");
        result.User.Username.Should().Be("newuser");
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ShouldThrowInvalidOperationException()
    {
        var createUserDto = new CreateUserDto
        {
            Email = "test@example.com", 
            Username = "newuser",
            FirstName = "New",
            LastName = "User",
            Password = "password123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.RegisterAsync(createUserDto));
    }

    [Fact]
    public void GenerateJwtToken_WithValidUser_ShouldReturnValidToken()
    {
        var userDto = new UserDto
        {
            Id = 1,
            Email = "test@example.com",
            Username = "testuser",
            FirstName = "Test",
            LastName = "User",
            Role = "Customer"
        };

        var token = _authService.GenerateJwtToken(userDto);

        token.Should().NotBeNullOrEmpty();
        token.Should().Contain(".");
    }

    [Fact]
    public async Task ValidateTokenAsync_WithValidToken_ShouldReturnTrue()
    {
        var userDto = new UserDto
        {
            Id = 1,
            Email = "test@example.com",
            Username = "testuser",
            FirstName = "Test",
            LastName = "User",
            Role = "Customer"
        };
        var token = _authService.GenerateJwtToken(userDto);

        var result = await _authService.ValidateTokenAsync(token);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task ValidateTokenAsync_WithInvalidToken_ShouldReturnFalse()
    {

        var invalidToken = "invalid.token.here";


        var result = await _authService.ValidateTokenAsync(invalidToken);


        result.Should().BeFalse();
    }

    private void SeedTestData()
    {
        var user = new User
        {
            Id = 1,
            Email = "test@example.com",
            Username = "testuser",
            FirstName = "Test",
            LastName = "User",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}