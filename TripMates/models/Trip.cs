
namespace TripMates.Models
{
    // Stores the main information about a trip.
    public class Trip
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Destination { get; set; } = "";

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal Budget { get; set; }

        // A trip can contain multiple activities and expenses.
        public List<Activity> Activities { get; set; } = new();

        public List<Expense> Expenses { get; set; } = new();
    }
}
