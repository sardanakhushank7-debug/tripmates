
namespace TripMates.Models
{
    // Stores individual expenses for a trip.
    public class Expense
    {
        public int Id { get; set; }

        public string Category { get; set; } = "";

        public string Description { get; set; } = "";

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public int TripId { get; set; }

        public Trip? Trip { get; set; }
    }
}
