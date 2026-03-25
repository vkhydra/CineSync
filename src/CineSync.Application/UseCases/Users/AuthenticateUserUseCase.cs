namespace CineSync.Application.UseCases.Users;

using CineSync.Application.DTOs.User;
using CineSync.Application.Interfaces;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Exceptions;
using AutoMapper;

/// <summary>
/// Use Case: Autenticar usuário (login) e gerar token JWT
/// </summary>
public class AuthenticateUserUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IMapper _mapper;

    public AuthenticateUserUseCase(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenGenerator tokenGenerator,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _tokenGenerator = tokenGenerator ?? throw new ArgumentNullException(nameof(tokenGenerator));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<LoginResponseDto> ExecuteAsync(LoginRequestDto dto)
    {
        // Buscar usuário pelo email
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
        if (user == null)
            throw new UserNotFoundException(Guid.Empty);

        // Validar senha
        if (!_passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Email ou senha inválidos.");

        // Gerar token JWT
        var token = _tokenGenerator.GenerateToken(user.Id, user.Email);

        var userDto = _mapper.Map<UserResponseDto>(user);
        return new LoginResponseDto(token, userDto);
    }
}
