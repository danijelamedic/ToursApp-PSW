using Microsoft.EntityFrameworkCore;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.Users.Infrastructure.Data;

public class UsersDbContext : DbContext
{
    public UsersDbContext(DbContextOptions<UsersDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserInterest> UserInterests => Set<UserInterest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserInterest>().HasKey(ui => ui.Id);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Interests)
            .WithOne()
            .HasForeignKey(ui => ui.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>().HasData(
           new
           {
               Id = 1L,
               Username = "admin",
               PasswordHash = "$2a$11$zMCIobvDdvzCm3oHA5Z.DexLpnjuHY54x9BA91ckLEsMkD.qtdJsm",
               FirstName = "Admin",
               LastName = "Admin",
               Email = "slike.rimini2024@gmail.com",
               Role = UserRole.Admin,
               WantsRecommendations = false,
               FailedLoginAttempts = 0,
               IsBlocked = false,
               BlockCount = 0,
               BonusPoints = 0m
           },
           new
           {
               Id = 2L,
               Username = "guide1",
               PasswordHash = "$2a$11$8v4vuL1aSX8AcIi3u9eUauIvH8xrni9SEG1r13j3P9qeYw4hKZRVO",
               FirstName = "Guide",
               LastName = "One",
               Email = "slike.rimini2024@gmail.com",
               Role = UserRole.Guide,
               WantsRecommendations = false,
               FailedLoginAttempts = 0,
               IsBlocked = false,
               BlockCount = 0,
               BonusPoints = 0m
           });


        base.OnModelCreating(modelBuilder);
    }
}