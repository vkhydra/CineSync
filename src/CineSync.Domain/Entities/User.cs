namespace CineSync.Domain.Entities;

/// <summary>
/// Agregado raiz de Usuário
/// Responsável por dados de autenticação e perfil do usuário
/// </summary>
public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string Name { get; private set; }
    public DateTime DateCreated { get; private set; }
    public DateTime DateUpdated { get; private set; }

    /// <summary>
    /// Coleção de registros de visualização do usuário
    /// </summary>
    public ICollection<MediaViewingRecord> ViewingRecords { get; private set; } = new List<MediaViewingRecord>();

    // Construtor privado para uso do EF Core
    private User() { }

    /// <summary>
    /// Factory method para criar um novo usuário
    /// </summary>
    public static User Create(string email, string passwordHash, string name)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email não pode ser vazio.", nameof(email));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash não pode ser vazio.", nameof(passwordHash));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name não pode ser vazio.", nameof(name));

        var now = DateTime.UtcNow;
        return new User
        {
            Id = Guid.NewGuid(),
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash,
            Name = name,
            DateCreated = now,
            DateUpdated = now
        };
    }

    /// <summary>
    /// Adiciona um registro de visualização de mídia
    /// </summary>
    public void AddViewingRecord(MediaViewingRecord record)
    {
        if (record == null)
            throw new ArgumentNullException(nameof(record));

        if (record.UserId != Id)
            throw new InvalidOperationException("Registro de visualização não pertence a este usuário.");

        ViewingRecords.Add(record);
        DateUpdated = DateTime.UtcNow;
    }

    /// <summary>
    /// Remove um registro de visualização
    /// </summary>
    public void RemoveViewingRecord(MediaViewingRecord record)
    {
        if (record == null)
            throw new ArgumentNullException(nameof(record));

        ViewingRecords.Remove(record);
        DateUpdated = DateTime.UtcNow;
    }
}
