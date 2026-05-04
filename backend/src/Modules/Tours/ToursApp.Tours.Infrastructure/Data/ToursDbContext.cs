using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Infrastructure.Data;

public class ToursDbContext : DbContext
{
    public ToursDbContext(DbContextOptions<ToursDbContext> options) : base(options)
    {
    }

    public DbSet<Tour> Tours => Set<Tour>();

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

        base.OnModelCreating(modelBuilder);
    }
}