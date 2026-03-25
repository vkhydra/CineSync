namespace CineSync.Application.UseCases.Viewing;

using CineSync.Application.DTOs.Viewing;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Obter todos os registros de visualização de um usuário
/// </summary>
public class GetUserViewingRecordsUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetUserViewingRecordsUseCase(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<UserViewingRecordsDto> ExecuteAsync(Guid userId)
    {
        // Validar se o usuário existe
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new UserNotFoundException(userId);

        var records = await _unitOfWork.ViewingRecords.GetByUserAsync(userId);
        var recordDtos = _mapper.Map<IEnumerable<ViewingRecordResponseDto>>(records);

        return new UserViewingRecordsDto(userId, recordDtos);
    }
}
