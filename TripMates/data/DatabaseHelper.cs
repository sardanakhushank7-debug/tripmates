
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace TripMates.Data
{
    public static class DatabaseHelper
    {
        // Returns the database connection options used throughout the app.
        public static DbContextOptions<TripMatesDbContext> GetOptions()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "TripMates");

            Directory.CreateDirectory(folder);

            string databasePath = Path.Combine(folder, "TripMates.db");

            return new DbContextOptionsBuilder<TripMatesDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;
        }

        // Creates a new database context whenever needed.
        public static TripMatesDbContext CreateContext()
        {
            return new TripMatesDbContext(GetOptions());
        }
    }
}
