namespace CineSync.API.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CineSync.Application.DTOs.Media;
using CineSync.Application.UseCases.Medias;
using CineSync.Application.Validators;

[ApiController]
[Route("api/[controller]")]
public class MediasController : ControllerBase
{
    private readonly AddMediaUseCase _addMediaUseCase;
    private readonly GetMediasUseCase _getMediasUseCase;
    private readonly GetMediaDetailUseCase _getMediaDetailUseCase;
    private readonly UpdateMediaUseCase _updateMediaUseCase;
    private readonly DeleteMediaUseCase _deleteMediaUseCase;
    private readonly CreateMediaValidator _createMediaValidator;
    private readonly UpdateMediaValidator _updateMediaValidator;
    private readonly ILogger<MediasController> _logger;

    public MediasController(
        AddMediaUseCase addMediaUseCase,
        GetMediasUseCase getMediasUseCase,
        GetMediaDetailUseCase getMediaDetailUseCase,
        UpdateMediaUseCase updateMediaUseCase,
        DeleteMediaUseCase deleteMediaUseCase,
        CreateMediaValidator createMediaValidator,
        UpdateMediaValidator updateMediaValidator,
        ILogger<MediasController> logger)
    {
        _addMediaUseCase = addMediaUseCase;
        _getMediasUseCase = getMediasUseCase;
        _getMediaDetailUseCase = getMediaDetailUseCase;
        _updateMediaUseCase = updateMediaUseCase;
        _deleteMediaUseCase = deleteMediaUseCase;
        _createMediaValidator = createMediaValidator;
        _updateMediaValidator = updateMediaValidator;
        _logger = logger;
    }

    /// <summary>
    /// Listar todas as mídias (com filtro opcional por tipo)
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<MediaResponseDto>>> GetMedias([FromQuery] int? type = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var query = new GetMediasQueryDto(type, pageNumber, pageSize);
            var result = await _getMediasUseCase.ExecuteAsync(query);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting medias");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Obter detalhes de uma mídia específica
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<MediaResponseDto>> GetMediaDetail(Guid id)
    {
        try
        {
            var result = await _getMediaDetailUseCase.ExecuteAsync(id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting media detail: {MediaId}", id);
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Adicionar nova mídia ao catálogo
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<MediaResponseDto>> AddMedia([FromBody] CreateMediaDto dto)
    {
        try
        {
            // Validar
            var validation = await _createMediaValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await _addMediaUseCase.ExecuteAsync(dto);
            _logger.LogInformation("Media added successfully: {Title}", dto.Title);
            return CreatedAtAction(nameof(GetMediaDetail), new { id = result.Id }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding media");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Atualizar informações de uma mídia
    /// </summary>
    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<MediaResponseDto>> UpdateMedia(Guid id, [FromBody] UpdateMediaDto dto)
    {
        try
        {
            // Validar
            var validation = await _updateMediaValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await _updateMediaUseCase.ExecuteAsync(id, dto);
            _logger.LogInformation("Media updated successfully: {MediaId}", id);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating media: {MediaId}", id);
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Deletar uma mídia do catálogo
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteMedia(Guid id)
    {
        try
        {
            await _deleteMediaUseCase.ExecuteAsync(id);
            _logger.LogInformation("Media deleted successfully: {MediaId}", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting media: {MediaId}", id);
            return NotFound(new { error = ex.Message });
        }
    }
}
