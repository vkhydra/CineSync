namespace CineSync.Domain.Aggregates;

using CineSync.Domain.Entities;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllAsync();
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(Guid id);
}

public interface IMediaRepository
{
    Task<Media?> GetByIdAsync(Guid id);
    Task<IEnumerable<Media>> GetAllAsync();
    Task<IEnumerable<Media>> GetByTypeAsync(int mediaType);
    Task AddAsync(Media media);
    Task UpdateAsync(Media media);
    Task DeleteAsync(Guid id);
}

public interface IMediaViewingRepository
{
    Task<MediaViewingRecord?> GetByIdAsync(Guid id);
    Task<MediaViewingRecord?> GetByUserAndMediaAsync(Guid userId, Guid mediaId);
    Task<IEnumerable<MediaViewingRecord>> GetByUserAsync(Guid userId);
    Task<IEnumerable<MediaViewingRecord>> GetByMediaAsync(Guid mediaId);
    Task AddAsync(MediaViewingRecord record);
    Task UpdateAsync(MediaViewingRecord record);
    Task DeleteAsync(Guid id);
}

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IMediaRepository Medias { get; }
    IMediaViewingRepository ViewingRecords { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}
