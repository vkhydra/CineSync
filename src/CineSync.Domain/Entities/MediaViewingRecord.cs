namespace CineSync.Domain.Entities;

using CineSync.Domain.ValueObjects;

/// <summary>
/// Agregado raiz de Registro de Visualização
/// Rastreia o status de visualização de uma mídia por um usuário
/// 
/// REGRA CRÍTICA DE NEGÓCIO:
/// O usuário marca manualmente o status. Não há inferência ou atualização automática.
/// O próprio usuário é quem decide e marca manualmente o que já assistiu.
/// </summary>
public class MediaViewingRecord
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid MediaId { get; private set; }
    public int Status { get; private set; } // ViewingStatus enum value
    public DateTime DateAdded { get; private set; }
    public DateTime DateUpdated { get; private set; }

    // Referências de navegação do EF Core
    public User? User { get; private set; }
    public Media? Media { get; private set; }

    // Construtor privado para uso do EF Core
    private MediaViewingRecord() { }

    /// <summary>
    /// Factory method para criar um novo registro de visualização
    /// Sempre começa com status NotStarted (1)
    /// </summary>
    public static MediaViewingRecord Create(Guid userId, Guid mediaId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId não pode estar vazio.", nameof(userId));

        if (mediaId == Guid.Empty)
            throw new ArgumentException("MediaId não pode estar vazio.", nameof(mediaId));

        var now = DateTime.UtcNow;
        return new MediaViewingRecord
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            MediaId = mediaId,
            Status = (int)ViewingStatus.NotStarted,
            DateAdded = now,
            DateUpdated = now
        };
    }

    /// <summary>
    /// Atualiza o status de visualização
    /// REGRA: O usuário marca manualmente o novo status
    /// </summary>
    public void UpdateStatus(int newStatus)
    {
        if (newStatus < 1 || newStatus > 3)
            throw new InvalidOperationException($"Status inválido '{newStatus}'. Valores válidos: 1 (NotStarted), 2 (InProgress), 3 (Completed).");

        Status = newStatus;
        DateUpdated = DateTime.UtcNow;
    }

    /// <summary>
    /// Valida se o status atual é válido
    /// </summary>
    public bool IsValidStatus()
    {
        return Status >= 1 && Status <= 3;
    }

    /// <summary>
    /// Retorna uma descrição do status
    /// </summary>
    public string GetStatusDescription()
    {
        return (ViewingStatus)Status switch
        {
            ViewingStatus.NotStarted => "Não iniciado",
            ViewingStatus.InProgress => "Em progresso",
            ViewingStatus.Completed => "Concluído",
            _ => "Status desconhecido"
        };
    }
}
