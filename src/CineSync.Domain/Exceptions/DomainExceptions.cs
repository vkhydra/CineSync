namespace CineSync.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception innerException) : base(message, innerException) { }
}

public class UserAlreadyExistsException : DomainException
{
    public UserAlreadyExistsException(string email)
        : base($"Um usuário com o email '{email}' já existe.") { }
}

public class UserNotFoundException : DomainException
{
    public UserNotFoundException(Guid userId)
        : base($"Usuário com ID '{userId}' não foi encontrado.") { }
}

public class MediaNotFoundException : DomainException
{
    public MediaNotFoundException(Guid mediaId)
        : base($"Mídia com ID '{mediaId}' não foi encontrada.") { }
}

public class InvalidViewingStatusException : DomainException
{
    public InvalidViewingStatusException(string message)
        : base(message) { }
}

public class UnauthorizedAccessException : DomainException
{
    public UnauthorizedAccessException(string message)
        : base(message) { }
}
