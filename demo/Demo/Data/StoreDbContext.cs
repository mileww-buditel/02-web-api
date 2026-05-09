namespace Demo.Data;

using Microsoft.EntityFrameworkCore;
using Models.Data;

using static Common.Constants.ValidationConstants;

public sealed class StoreDbContext(
    DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<ProductDataModel> Products { get; init; }

    public DbSet<Category> Categories { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .Entity<Category>()
            .Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(CategoryNameMaxLength);

        modelBuilder
            .Entity<ProductDataModel>()
            .Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(ProductNameMaxLength);

        modelBuilder
            .Entity<ProductDataModel>()
            .Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(ProductDescriptionMaxLength);

        modelBuilder
            .Entity<ProductDataModel>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
