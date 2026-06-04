using Microsoft.EntityFrameworkCore;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Infrastructure.Data;

public class ToursDbContext : DbContext
{
    public ToursDbContext(DbContextOptions<ToursDbContext> options) : base(options)
    {
    }

    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<KeyPoint> KeyPoints => Set<KeyPoint>();
    public DbSet<TourRating> TourRatings => Set<TourRating>();
    public DbSet<TourProblem> TourProblems => Set<TourProblem>();
    public DbSet<TourProblemStatusEvent> TourProblemStatusEvents => Set<TourProblemStatusEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tour>(builder =>
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(t => t.Difficulty)
                .IsRequired();

            builder.Property(t => t.Category)
                .IsRequired();

            builder.Property(t => t.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(t => t.Date)
                .IsRequired();

            builder.Property(t => t.Status)
                .IsRequired();

            builder.Property(t => t.GuideId)
                .IsRequired();
        });

        modelBuilder.Entity<KeyPoint>(builder =>
        {
            builder.HasKey(kp => kp.Id);

            builder.Property(kp => kp.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(kp => kp.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(kp => kp.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(kp => kp.Latitude)
                .IsRequired();

            builder.Property(kp => kp.Longitude)
                .IsRequired();

            builder.Property(kp => kp.TourId)
                .IsRequired();

            builder.HasOne(kp => kp.Tour)
                .WithMany(t => t.KeyPoints)
                .HasForeignKey(kp => kp.TourId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}