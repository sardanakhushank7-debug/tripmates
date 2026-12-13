
namespace TripMates.Models
{
    // Represents an activity scheduled during a trip.
    public class Activity
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public DateTime Date { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public decimal EstimatedCost { get; set; }

        public int TripId { get; set; }

        public Trip? Trip { get; set; }
    }
}
