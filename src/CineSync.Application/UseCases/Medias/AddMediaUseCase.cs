namespace CineSync.Application.UseCases.Medias;

using CineSync.Application.DTOs.Media;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Entities;
using AutoMapper;

/// <summary>
/// Use Case: Adicionar uma nova mídia ao catálogo
/// </summary>
public class AddMediaUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AddMediaUseCase(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<MediaResponseDto> ExecuteAsync(CreateMediaDto dto)
    {
        var media = Media.Create(dto.Type, dto.Title, dto.Description, dto.Year);

        await _unitOfWork.Medias.AddAsync(media);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<MediaResponseDto>(media);
    }
}
