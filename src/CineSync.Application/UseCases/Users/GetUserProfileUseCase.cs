namespace CineSync.Application.UseCases.Users;

using CineSync.Application.DTOs.User;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Obter perfil do usuário autenticado
/// </summary>
public class GetUserProfileUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetUserProfileUseCase(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<UserResponseDto> ExecuteAsync(Guid userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null)
            throw new UserNotFoundException(userId);

        return _mapper.Map<UserResponseDto>(user);
    }
}
