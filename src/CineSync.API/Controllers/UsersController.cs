namespace CineSync.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CineSync.Application.DTOs.User;
using CineSync.Application.UseCases.Users;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly GetUserProfileUseCase _getUserProfileUseCase;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        GetUserProfileUseCase getUserProfileUseCase,
        ILogger<UsersController> logger)
    {
        _getUserProfileUseCase = getUserProfileUseCase;
        _logger = logger;
    }

    /// <summary>
    /// Obter perfil do usuário autenticado
    /// </summary>
    [HttpGet("me")]
    public async Task<ActionResult<UserResponseDto>> GetProfile()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized(new { error = "Usuário não autenticado" });

            var result = await _getUserProfileUseCase.ExecuteAsync(userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user profile");
            return NotFound(new { error = ex.Message });
        }
    }
}
