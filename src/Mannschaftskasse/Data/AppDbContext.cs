using Mannschaftskasse.Models;
using Microsoft.EntityFrameworkCore;

namespace Mannschaftskasse.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Due> Dues => Set<Due>();
    public DbSet<Punishment> Punishments => Set<Punishment>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<ImportLog> ImportLogs => Set<ImportLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasIndex(p => p.Name).IsUnique();
            entity.HasIndex(p => p.ExternalUserId);
        });

        modelBuilder.Entity<Due>(entity =>
        {
            entity.HasIndex(d => new { d.PlayerId, d.DueName }).IsUnique();
        });

        modelBuilder.Entity<Punishment>(entity =>
        {
            entity.HasIndex(p => p.PlayerId);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasIndex(t => t.PlayerId);
            entity.HasIndex(t => t.TransactionDate);
        });
    }
}
