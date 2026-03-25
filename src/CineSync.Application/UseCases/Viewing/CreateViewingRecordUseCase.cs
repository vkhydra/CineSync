namespace CineSync.Application.UseCases.Viewing;

using CineSync.Application.DTOs.Viewing;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Entities;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Criar um novo registro de visualização
/// REGRA: Quando um usuário quer começar a acompanhar uma mídia, cria um registro com status "Não iniciado"
/// O usuário pode então ir atualizando o status manualmente conforme assiste
/// </summary>
public class CreateViewingRecordUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateViewingRecordUseCase(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ViewingRecordResponseDto> ExecuteAsync(Guid userId, CreateViewingRecordDto dto)
    {
        // Validar se o usuário existe
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new UserNotFoundException(userId);

        // Validar se a mídia existe
        var media = await _unitOfWork.Medias.GetByIdAsync(dto.MediaId);
        if (media == null)
            throw new MediaNotFoundException(dto.MediaId);

        // Verificar se já existe registro desta mídia para este usuário
        var existingRecord = await _unitOfWork.ViewingRecords.GetByUserAndMediaAsync(userId, dto.MediaId);
        if (existingRecord != null)
            throw new InvalidOperationException("Este usuário já está rastreando esta mídia.");

        // Criar novo registro de visualização
        var record = MediaViewingRecord.Create(userId, dto.MediaId);

        // Adicionar ao usuário e ao banco
        user.AddViewingRecord(record);
        await _unitOfWork.ViewingRecords.AddAsync(record);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ViewingRecordResponseDto>(record);
    }
}
