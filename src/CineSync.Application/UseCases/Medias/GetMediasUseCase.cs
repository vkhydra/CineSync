namespace CineSync.Application.UseCases.Medias;

using CineSync.Application.DTOs.Media;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Obter todas as mídias ou filtrar por tipo
/// </summary>
public class GetMediasUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetMediasUseCase(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<IEnumerable<MediaResponseDto>> ExecuteAsync(GetMediasQueryDto query)
    {
        IEnumerable<Domain.Entities.Media> medias;

        if (query.Type.HasValue)
            medias = await _unitOfWork.Medias.GetByTypeAsync(query.Type.Value);
        else
            medias = await _unitOfWork.Medias.GetAllAsync();

        // Implementar paginação simples
        var paginatedMedias = medias
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize);

        return _mapper.Map<IEnumerable<MediaResponseDto>>(paginatedMedias);
    }
}
