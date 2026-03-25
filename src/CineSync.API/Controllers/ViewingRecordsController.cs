namespace CineSync.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CineSync.Application.DTOs.Viewing;
using CineSync.Application.UseCases.Viewing;
using CineSync.Application.Validators;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ViewingRecordsController : ControllerBase
{
    private readonly CreateViewingRecordUseCase _createViewingRecordUseCase;
    private readonly UpdateViewingStatusUseCase _updateViewingStatusUseCase;
    private readonly GetUserViewingRecordsUseCase _getUserViewingRecordsUseCase;
    private readonly DeleteViewingRecordUseCase _deleteViewingRecordUseCase;
    private readonly UpdateViewingStatusValidator _updateStatusValidator;
    private readonly ILogger<ViewingRecordsController> _logger;

    public ViewingRecordsController(
        CreateViewingRecordUseCase createViewingRecordUseCase,
        UpdateViewingStatusUseCase updateViewingStatusUseCase,
        GetUserViewingRecordsUseCase getUserViewingRecordsUseCase,
        DeleteViewingRecordUseCase deleteViewingRecordUseCase,
        UpdateViewingStatusValidator updateStatusValidator,
        ILogger<ViewingRecordsController> logger)
    {
        _createViewingRecordUseCase = createViewingRecordUseCase;
        _updateViewingStatusUseCase = updateViewingStatusUseCase;
        _getUserViewingRecordsUseCase = getUserViewingRecordsUseCase;
        _deleteViewingRecordUseCase = deleteViewingRecordUseCase;
        _updateStatusValidator = updateStatusValidator;
        _logger = logger;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            throw new UnauthorizedAccessException("Usuário não autenticado");
        return userId;
    }

    /// <summary>
    /// Obter todos os registros de visualização do usuário autenticado
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<UserViewingRecordsDto>> GetMyViewingRecords()
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _getUserViewingRecordsUseCase.ExecuteAsync(userId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting viewing records");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Criar novo registro de visualização (começar a acompanhar uma mídia)
    /// Começa com status "Não iniciado"
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ViewingRecordResponseDto>> CreateViewingRecord([FromBody] CreateViewingRecordDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _createViewingRecordUseCase.ExecuteAsync(userId, dto);
            _logger.LogInformation("Viewing record created: {UserId} - {MediaId}", userId, dto.MediaId);
            return CreatedAtAction(nameof(GetMyViewingRecords), result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating viewing record");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Atualizar status de visualização de uma mídia
    /// REGRA: O usuário marca manualmente o novo status
    /// Valores: 1=Não iniciado, 2=Em progresso, 3=Concluído
    /// </summary>
    [HttpPut("{recordId}/status")]
    public async Task<ActionResult<ViewingRecordResponseDto>> UpdateViewingStatus(Guid recordId, [FromBody] UpdateViewingStatusDto dto)
    {
        try
        {
            // Validar
            var validation = await _updateStatusValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var userId = GetCurrentUserId();
            var result = await _updateViewingStatusUseCase.ExecuteAsync(userId, recordId, dto);
            _logger.LogInformation("Viewing status updated: {UserId} - {RecordId} - Status:{Status}", userId, recordId, dto.Status);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating viewing status");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Deletar um registro de visualização (parar de acompanhar uma mídia)
    /// </summary>
    [HttpDelete("{recordId}")]
    public async Task<IActionResult> DeleteViewingRecord(Guid recordId)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _deleteViewingRecordUseCase.ExecuteAsync(userId, recordId);
            _logger.LogInformation("Viewing record deleted: {UserId} - {RecordId}", userId, recordId);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting viewing record");
            return BadRequest(new { error = ex.Message });
        }
    }
}
