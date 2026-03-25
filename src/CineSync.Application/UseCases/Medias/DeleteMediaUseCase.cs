namespace CineSync.Application.UseCases.Medias;

using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;

/// <summary>
/// Use Case: Deletar uma mídia do catálogo
/// </summary>
public class DeleteMediaUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMediaUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task ExecuteAsync(Guid mediaId)
    {
        var media = await _unitOfWork.Medias.GetByIdAsync(mediaId);
        if (media == null)
            throw new MediaNotFoundException(mediaId);

        await _unitOfWork.Medias.DeleteAsync(mediaId);
        await _unitOfWork.SaveChangesAsync();
    }
}
