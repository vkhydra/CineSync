namespace CineSync.Application.Interfaces;

/// <summary>
/// Interface para hashing de senhas
/// </summary>
public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

/// <summary>
/// Interface para geração de tokens JWT
/// </summary>
public interface ITokenGenerator
{
    string GenerateToken(Guid userId, string email);
}
