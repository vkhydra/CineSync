namespace CineSync.Domain.Entities;

/// <summary>
/// Agregado raiz de Mídia
/// Representa um filme, série ou anime no catálogo
/// </summary>
public class Media
{
    public Guid Id { get; private set; }
    public int Type { get; private set; } // MediaType enum value
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public int? Year { get; private set; }
    public DateTime DateCreated { get; private set; }
    public DateTime DateUpdated { get; private set; }

    /// <summary>
    /// Coleção de registros de visualização para esta mídia
    /// </summary>
    public ICollection<MediaViewingRecord> ViewingRecords { get; private set; } = new List<MediaViewingRecord>();

    // Construtor privado para uso do EF Core
    private Media() { }

    /// <summary>
    /// Factory method para criar uma nova mídia
    /// </summary>
    public static Media Create(int mediaType, string title, string? description = null, int? year = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Título não pode ser vazio.", nameof(title));

        if (mediaType < 1 || mediaType > 3)
            throw new ArgumentException("Tipo de mídia inválido.", nameof(mediaType));

        var now = DateTime.UtcNow;
        return new Media
        {
            Id = Guid.NewGuid(),
            Type = mediaType,
            Title = title,
            Description = description,
            Year = year,
            DateCreated = now,
            DateUpdated = now
        };
    }

    /// <summary>
    /// Atualiza informações da mídia
    /// </summary>
    public void Update(string title, string? description = null, int? year = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Título não pode ser vazio.", nameof(title));

        Title = title;
        Description = description;
        Year = year;
        DateUpdated = DateTime.UtcNow;
    }
}
