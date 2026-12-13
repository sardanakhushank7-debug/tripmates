
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace TripMates.Data
{
    public static class DatabaseInitializer
    {
        // Creates the database automatically if it does not exist.
        public static async Task InitializeAsync()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "TripMates");

            Directory.CreateDirectory(folder);

            string databasePath = Path.Combine(folder, "TripMates.db");

            var options = new DbContextOptionsBuilder<TripMatesDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;

            // Open the database and create its tables.
            await using var db = new TripMatesDbContext(options);

            await db.Database.EnsureCreatedAsync();
        }
    }
}
