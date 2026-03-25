namespace CineSync.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using CineSync.Domain.Aggregates;
using CineSync.Domain.Entities;

/// <summary>
/// Repositório base para operações CRUD comuns
/// </summary>
public abstract class BaseRepository<T> where T : class
{
    protected readonly CineSyncDbContext _context;

    protected BaseRepository(CineSyncDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
    }

    public async Task UpdateAsync(T entity)
    {
        _context.Set<T>().Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
        }
        await Task.CompletedTask;
    }
}

/// <summary>
/// Repositório de Usuários
/// </summary>
public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(CineSyncDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant());
    }
}

/// <summary>
/// Repositório de Mídias
/// </summary>
public class MediaRepository : BaseRepository<Media>, IMediaRepository
{
    public MediaRepository(CineSyncDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Media>> GetByTypeAsync(int mediaType)
    {
        return await _context.Medias
            .Where(m => m.Type == mediaType)
            .ToListAsync();
    }
}

/// <summary>
/// Repositório de Registros de Visualização
/// </summary>
public class MediaViewingRepository : BaseRepository<MediaViewingRecord>, IMediaViewingRepository
{
    public MediaViewingRepository(CineSyncDbContext context) : base(context)
    {
    }

    public async Task<MediaViewingRecord?> GetByUserAndMediaAsync(Guid userId, Guid mediaId)
    {
        return await _context.ViewingRecords
            .FirstOrDefaultAsync(vr => vr.UserId == userId && vr.MediaId == mediaId);
    }

    public async Task<IEnumerable<MediaViewingRecord>> GetByUserAsync(Guid userId)
    {
        return await _context.ViewingRecords
            .Where(vr => vr.UserId == userId)
            .Include(vr => vr.Media)
            .ToListAsync();
    }

    public async Task<IEnumerable<MediaViewingRecord>> GetByMediaAsync(Guid mediaId)
    {
        return await _context.ViewingRecords
            .Where(vr => vr.MediaId == mediaId)
            .Include(vr => vr.User)
            .ToListAsync();
    }
}

/// <summary>
/// Unit of Work: Gerencia transações e agregados os repositórios
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly CineSyncDbContext _context;
    private IUserRepository? _userRepository;
    private IMediaRepository? _mediaRepository;
    private IMediaViewingRepository? _viewingRepository;

    public UnitOfWork(CineSyncDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public IUserRepository Users => _userRepository ??= new UserRepository(_context);
    public IMediaRepository Medias => _mediaRepository ??= new MediaRepository(_context);
    public IMediaViewingRepository ViewingRecords => _viewingRepository ??= new MediaViewingRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            await _context.Database.CommitTransactionAsync();
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
    }

    public async Task RollbackAsync()
    {
        await _context.Database.RollbackTransactionAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
