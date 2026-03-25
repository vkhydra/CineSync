namespace CineSync.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using CineSync.Application.DTOs.User;
using CineSync.Application.UseCases.Users;
using CineSync.Application.Validators;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly RegisterUserUseCase _registerUseCase;
    private readonly AuthenticateUserUseCase _authenticateUseCase;
    private readonly CreateUserValidator _createUserValidator;
    private readonly LoginRequestValidator _loginValidator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        RegisterUserUseCase registerUseCase,
        AuthenticateUserUseCase authenticateUseCase,
        CreateUserValidator createUserValidator,
        LoginRequestValidator loginValidator,
        ILogger<AuthController> logger)
    {
        _registerUseCase = registerUseCase;
        _authenticateUseCase = authenticateUseCase;
        _createUserValidator = createUserValidator;
        _loginValidator = loginValidator;
        _logger = logger;
    }

    /// <summary>
    /// Registrar novo usuário
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDto>> Register([FromBody] CreateUserDto dto)
    {
        try
        {
            // Validar
            var validation = await _createUserValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await _registerUseCase.ExecuteAsync(dto);
            _logger.LogInformation("User registered successfully: {Email}", dto.Email);
            return CreatedAtAction(nameof(Register), result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user: {Email}", dto.Email);
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Fazer login e receber token JWT
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto dto)
    {
        try
        {
            // Validar
            var validation = await _loginValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await _authenticateUseCase.ExecuteAsync(dto);
            _logger.LogInformation("User logged in successfully: {Email}", dto.Email);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging in user: {Email}", dto.Email);
            return Unauthorized(new { error = ex.Message });
        }
    }
}
