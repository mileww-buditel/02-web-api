namespace Exercise.Data;

using Microsoft.EntityFrameworkCore;
using Models.Data;

using static Common.Constants.ValidationConstants;

public sealed class GameDbContext(
    DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<GameDataModel> Games { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .Entity<GameDataModel>()
            .Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(GameTitleMaxLength);

        modelBuilder
            .Entity<GameDataModel>()
            .Property(g => g.Genre)
            .IsRequired()
            .HasMaxLength(GameGenreMaxLength);
    }
}
