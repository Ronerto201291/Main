using Microsoft.AspNetCore.Mvc;
using Observability.Platform.Api.Services;

namespace Observability.Platform.Api.Controllers;

/// <summary>
/// DTO para login
/// </summary>
public class LoginRequest
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
}

/// <summary>
/// DTO para respuesta de token
/// </summary>
public class TokenResponse
{
    public string AccessToken { get; set; } = null!;
    public string TokenType { get; set; } = "Bearer";
    public int ExpiresIn { get; set; }
    public string Username { get; set; } = null!;
}

/// <summary>
/// Controller para autenticación
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;
    private readonly IConfiguration _configuration;

    // Usuarios hardcodeados para demostración (reemplazar con BD en producción)
    private static readonly Dictionary<string, (string Password, string[] Roles)> Users = new()
    {
        { "admin", ("admin123", new[] { "Admin", "User" }) },
        { "operator", ("operator123", new[] { "Operator", "User" }) },
        { "viewer", ("viewer123", new[] { "Viewer" }) }
    };

    public AuthController(IAuthService authService, ILogger<AuthController> logger, IConfiguration configuration)
    {
        _authService = authService;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Login y obtener JWT token
    /// </summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        _logger.LogInformation("Login attempt for user: {Username}", request.Username);

        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { error = "Username and password are required" });
        }

        if (!Users.TryGetValue(request.Username, out var user))
        {
            return Unauthorized(new { error = "Invalid credentials" });
        }

        if (user.Password != request.Password)
        {
            return Unauthorized(new { error = "Invalid credentials" });
        }

        var token = _authService.GenerateToken(
            request.Username,
            request.Username,
            user.Roles
        );

        var expirationHours = int.Parse(_configuration["JwtSettings:ExpirationHours"] ?? "24");

        _logger.LogInformation("User {Username} logged in successfully", request.Username);

        return Ok(new TokenResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresIn = expirationHours * 3600,
            Username = request.Username
        });
    }

    /// <summary>
    /// Validar token JWT
    /// </summary>
    [HttpPost("validate")]
    public IActionResult ValidateToken([FromBody] string token)
    {
        var principal = _authService.ValidateToken(token);

        if (principal == null)
        {
            return Unauthorized(new { error = "Invalid token" });
        }

        return Ok(new { valid = true, username = principal.Identity?.Name });
    }

    /// <summary>
    /// Obtener API key (para integraciones)
    /// </summary>
    [HttpPost("api-key")]
    public IActionResult GetApiKey([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { error = "Username and password are required" });
        }

        if (!Users.TryGetValue(request.Username, out var user) || user.Password != request.Password)
        {
            return Unauthorized(new { error = "Invalid credentials" });
        }

        // Generar API key (en producción, almacenarla en BD)
        var apiKey = Convert.ToBase64String(
            System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)
        );

        _logger.LogInformation("API key generated for user: {Username}", request.Username);

        return Ok(new { apiKey, username = request.Username });
    }
}
