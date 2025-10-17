using Moq;
using SegurosVida.Application.DTOs;
using SegurosVida.Application.Services;
using SegurosVida.Domain.Entities;
using SegurosVida.Domain.Enums;
using SegurosVida.Domain.Interfaces;
using SegurosVida.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace SegurosVida.Tests;

public class PersonaServiceTests
{
    private readonly Mock<IPersonaRepository> _mockPersonaRepository;
    private readonly Mock<ILogger<PersonaService>> _mockLogger;
    private readonly PersonaService _personaService;

    public PersonaServiceTests()
    {
        _mockPersonaRepository = new Mock<IPersonaRepository>();
        _mockLogger = new Mock<ILogger<PersonaService>>();
        _personaService = new PersonaService(_mockPersonaRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetPersonaByIdAsync_WithExistingId_ReturnsPersonaDto()
    {
        // Arrange
        var personaId = 1;
        var persona = new Persona("Juan Pérez", "12345678", 30, Genero.Masculino)
        {
            Id = personaId
        };

        _mockPersonaRepository.Setup(repo => repo.GetByIdAsync(personaId))
                              .ReturnsAsync(persona);

        // Act
        var result = await _personaService.GetPersonaByIdAsync(personaId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(personaId, result.Id);
        Assert.Equal("Juan Pérez", result.NombreCompleto);
        Assert.Equal("12345678", result.Identificacion);
    }

    [Fact]
    public async Task GetPersonaByIdAsync_WithNonExistingId_ReturnsNull()
    {
        // Arrange
        var personaId = 999;
        _mockPersonaRepository.Setup(repo => repo.GetByIdAsync(personaId))
                              .ReturnsAsync((Persona?)null);

        // Act
        var result = await _personaService.GetPersonaByIdAsync(personaId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllPersonasAsync_ReturnsAllPersonas()
    {
        // Arrange
        var personas = new List<Persona>
        {
            new Persona("Juan Pérez", "12345678", 30, Genero.Masculino),
            new Persona("María García", "87654321", 25, Genero.Femenino)
        };

        _mockPersonaRepository.Setup(repo => repo.GetAllAsync())
                              .ReturnsAsync(personas);

        // Act
        var result = await _personaService.GetAllPersonasAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }
}

public class AuthServiceTests
{
    private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<ILogger<AuthService>> _mockLogger;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _mockUsuarioRepository = new Mock<IUsuarioRepository>();
        _mockConfiguration = new Mock<IConfiguration>();
        _mockLogger = new Mock<ILogger<AuthService>>();
        
        // Configurar JWT para tests
        _mockConfiguration.Setup(c => c["Jwt:Key"]).Returns("SuperSecretTestKeyWith32Characters!!");
        _mockConfiguration.Setup(c => c["Jwt:Issuer"]).Returns("TestIssuer");
        _mockConfiguration.Setup(c => c["Jwt:Audience"]).Returns("TestAudience");

        _authService = new AuthService(_mockUsuarioRepository.Object, _mockConfiguration.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsToken()
    {
        // Arrange
        var loginDto = new UsuarioLoginDto
        {
            Username = "admin",
            Password = "admin123"
        };

        var usuario = new Usuario("admin", "admin123", "Admin");

        _mockUsuarioRepository.Setup(repo => repo.GetByUsernameAsync(loginDto.Username))
                              .ReturnsAsync(usuario);

        // Act
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Token);
        Assert.Equal("Admin", result.Rol);
        Assert.Equal("admin", result.Username);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ThrowsException()
    {
        // Arrange
        var loginDto = new UsuarioLoginDto
        {
            Username = "admin",
            Password = "wrongpassword"
        };

        var usuario = new Usuario("admin", "admin123", "Admin");

        _mockUsuarioRepository.Setup(repo => repo.GetByUsernameAsync(loginDto.Username))
                              .ReturnsAsync(usuario);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => 
            _authService.LoginAsync(loginDto));
    }

    [Fact]
    public async Task LoginAsync_WithNonExistingUser_ThrowsException()
    {
        // Arrange
        var loginDto = new UsuarioLoginDto
        {
            Username = "nonexistent",
            Password = "password"
        };

        _mockUsuarioRepository.Setup(repo => repo.GetByUsernameAsync(loginDto.Username))
                              .ReturnsAsync((Usuario?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => 
            _authService.LoginAsync(loginDto));
    }
}

// Tests básicos de validación
public class ValidationTests
{
    [Fact]
    public void PersonaDto_WithValidData_ShouldBeValid()
    {
        // Arrange
        var dto = new PersonaDto
        {
            Id = 1,
            NombreCompleto = "Test User",
            Identificacion = "12345678",
            Edad = 25,
            Genero = Genero.Masculino,
            Estado = true
        };

        // Act & Assert
        Assert.NotNull(dto);
        Assert.Equal("Test User", dto.NombreCompleto);
    }

    [Fact]
    public void AtributosAdicionales_CanBeInitialized()
    {
        // Arrange & Act
        var atributos = new AtributosAdicionales
        {
            Maneja = true,
            UsaLentes = false,
            Diabetico = true
        };

        // Assert
        Assert.True(atributos.Maneja);
        Assert.False(atributos.UsaLentes);
        Assert.True(atributos.Diabetico);
    }
}