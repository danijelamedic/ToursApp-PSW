using Microsoft.EntityFrameworkCore;
using ToursApp.Shopping.Core.Domain.Cart;

namespace ToursApp.Shopping.Infrastructure.Data;

public class ShoppingDbContext : DbContext
{
    public DbSet<CartItem> CartItems => Set<CartItem>();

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
    }
}