namespace CineSync.Application.UseCases.Users;

using CineSync.Application.DTOs.User;
using CineSync.Application.Interfaces;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Entities;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Registrar um novo usuário
/// </summary>
public class RegisterUserUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;

    public RegisterUserUseCase(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<UserResponseDto> ExecuteAsync(CreateUserDto dto)
    {
        // Validar se o email já existe
        var existingUser = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new UserAlreadyExistsException(dto.Email);

        // Hash da senha
        var passwordHash = _passwordHasher.HashPassword(dto.Password);

        // Criar usuário
        var user = User.Create(dto.Email, passwordHash, dto.Name);

        // Salvar no banco
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<UserResponseDto>(user);
    }
}
