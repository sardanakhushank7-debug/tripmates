
using Microsoft.EntityFrameworkCore;
using TripMates.Models;

namespace TripMates.Data
{
    // This class connects our application to the SQLite database.
    public class TripMatesDbContext : DbContext
    {
        public DbSet<Trip> Trips { get; set; }

        public DbSet<Activity> Activities { get; set; }

        public DbSet<Expense> Expenses { get; set; }

        public TripMatesDbContext(DbContextOptions<TripMatesDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One trip can have many activities.
            modelBuilder.Entity<Trip>()
                .HasMany(t => t.Activities)
                .WithOne(a => a.Trip)
                .HasForeignKey(a => a.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            // One trip can have many expenses.
            modelBuilder.Entity<Trip>()
                .HasMany(t => t.Expenses)
                .WithOne(e => e.Trip)
                .HasForeignKey(e => e.TripId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
