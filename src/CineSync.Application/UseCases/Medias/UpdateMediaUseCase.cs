namespace CineSync.Application.UseCases.Medias;

using CineSync.Application.DTOs.Media;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Atualizar informações de uma mídia
/// </summary>
public class UpdateMediaUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateMediaUseCase(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<MediaResponseDto> ExecuteAsync(Guid mediaId, UpdateMediaDto dto)
    {
        var media = await _unitOfWork.Medias.GetByIdAsync(mediaId);
        if (media == null)
            throw new MediaNotFoundException(mediaId);

        media.Update(dto.Title, dto.Description, dto.Year);

        await _unitOfWork.Medias.UpdateAsync(media);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<MediaResponseDto>(media);
    }
}
