namespace CineSync.Application.UseCases.Medias;

using CineSync.Application.DTOs.Media;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Obter detalhes de uma mídia específica
/// </summary>
public class GetMediaDetailUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetMediaDetailUseCase(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<MediaResponseDto> ExecuteAsync(Guid mediaId)
    {
        var media = await _unitOfWork.Medias.GetByIdAsync(mediaId);
        if (media == null)
            throw new MediaNotFoundException(mediaId);

        return _mapper.Map<MediaResponseDto>(media);
    }
}
