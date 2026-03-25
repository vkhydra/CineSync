namespace CineSync.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using CineSync.Domain.Entities;

/// <summary>
/// DbContext do Entity Framework Core para CineSync
/// Configura o mapeamento das entidades para SQLite
/// </summary>
public class CineSyncDbContext : DbContext
{
    public CineSyncDbContext(DbContextOptions<CineSyncDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Media> Medias { get; set; } = null!;
    public DbSet<MediaViewingRecord> ViewingRecords { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.DateCreated).IsRequired();
            entity.Property(e => e.DateUpdated).IsRequired();

            entity.HasIndex(e => e.Email).IsUnique();

            // Relacionamento: User -> ViewingRecords (1:Many)
            entity.HasMany(u => u.ViewingRecords)
                .WithOne(vr => vr.User)
                .HasForeignKey(vr => vr.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configurar Media
        modelBuilder.Entity<Media>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).IsRequired();
            entity.Property(e => e.Title).IsRequired().HasMaxLength(512);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Year);
            entity.Property(e => e.DateCreated).IsRequired();
            entity.Property(e => e.DateUpdated).IsRequired();

            entity.HasIndex(e => e.Type);

            // Relacionamento: Media -> ViewingRecords (1:Many)
            entity.HasMany(m => m.ViewingRecords)
                .WithOne(vr => vr.Media)
                .HasForeignKey(vr => vr.MediaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configurar MediaViewingRecord
        modelBuilder.Entity<MediaViewingRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.MediaId).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.DateAdded).IsRequired();
            entity.Property(e => e.DateUpdated).IsRequired();

            // Índice composto: Um usuário só pode ter um registro por mídia
            entity.HasIndex(e => new { e.UserId, e.MediaId }).IsUnique();

            // Relacionamentos
            entity.HasOne(vr => vr.User)
                .WithMany(u => u.ViewingRecords)
                .HasForeignKey(vr => vr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(vr => vr.Media)
                .WithMany(m => m.ViewingRecords)
                .HasForeignKey(vr => vr.MediaId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
