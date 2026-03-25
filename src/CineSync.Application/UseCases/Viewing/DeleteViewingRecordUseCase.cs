namespace CineSync.Application.UseCases.Viewing;

using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;

/// <summary>
/// Use Case: Deletar um registro de visualização
/// O usuário pode remover qualquer mídia que esteja rastreando
/// </summary>
public class DeleteViewingRecordUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteViewingRecordUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task ExecuteAsync(Guid userId, Guid recordId)
    {
        var record = await _unitOfWork.ViewingRecords.GetByIdAsync(recordId);
        if (record == null)
            throw new InvalidOperationException("Registro de visualização não encontrado.");

        // Verificar se o registro pertence ao usuário autenticado
        if (record.UserId != userId)
            throw new UnauthorizedAccessException("Você não tem permissão para deletar este registro.");

        await _unitOfWork.ViewingRecords.DeleteAsync(recordId);
        await _unitOfWork.SaveChangesAsync();
    }
}
