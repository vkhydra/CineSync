namespace CineSync.Application.UseCases.Viewing;

using CineSync.Application.DTOs.Viewing;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Atualizar o status de visualização de uma mídia
/// REGRA CRÍTICA: O usuário marca manualmente o status. Não há inferência automática.
/// Possíveis transições: Qualquer status pode ir para qualquer outro status
/// (o usuário é quem decide)
/// </summary>
public class UpdateViewingStatusUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateViewingStatusUseCase(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ViewingRecordResponseDto> ExecuteAsync(Guid userId, Guid recordId, UpdateViewingStatusDto dto)
    {
        var record = await _unitOfWork.ViewingRecords.GetByIdAsync(recordId);
        if (record == null)
            throw new InvalidOperationException("Registro de visualização não encontrado.");

        // Verificar se o registro pertence ao usuário autenticado
        if (record.UserId != userId)
            throw new UnauthorizedAccessException("Você não tem permissão para atualizar este registro.");

        // Atualizar status (o método valida se é um status válido)
        record.UpdateStatus(dto.Status);

        await _unitOfWork.ViewingRecords.UpdateAsync(record);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ViewingRecordResponseDto>(record);
    }
}
