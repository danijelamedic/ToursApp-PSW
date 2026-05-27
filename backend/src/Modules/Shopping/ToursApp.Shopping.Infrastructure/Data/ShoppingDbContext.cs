using Microsoft.EntityFrameworkCore;
using ToursApp.Shopping.Core.Domain.Cart;
using ToursApp.Shopping.Core.Domain.Purchase;

namespace ToursApp.Shopping.Infrastructure.Data;

public class ShoppingDbContext : DbContext
{
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<PurchaseItem> PurchaseItems { get; set; }

    public ShoppingDbContext(DbContextOptions<ShoppingDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("CartItems");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.TouristId)
                .IsRequired();

            entity.Property(x => x.TourId)
                .IsRequired();

            entity.Property(x => x.AddedAt)
                .IsRequired();

            entity.HasIndex(x => new { x.TouristId, x.TourId })
                .IsUnique();
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.OriginalPrice)
                .HasColumnType("decimal(18,2)");

            entity.Property(p => p.UsedBonusPoints)
                .HasColumnType("decimal(18,2)");

            entity.Property(p => p.FinalPrice)
                .HasColumnType("decimal(18,2)");

            entity.HasMany(p => p.Items)
                .WithOne()
                .HasForeignKey(i => i.PurchaseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PurchaseItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.TourName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(i => i.Price)
                .HasColumnType("decimal(18,2)");

            entity.Property(i => i.TourDate)
                .IsRequired();
        });
    }
}