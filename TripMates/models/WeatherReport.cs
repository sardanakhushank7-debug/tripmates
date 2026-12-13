
namespace TripMates.Models
{
    // Stores the current weather and a short daily forecast.
    public class WeatherReport
    {
        public string Location { get; set; } = "";
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public string Condition { get; set; } = "";

        public List<DailyForecast> Forecast { get; set; } = new();
    }

    // Stores one day's forecast.
    public class DailyForecast
    {
        public string Date { get; set; } = "";
        public double MaxTemperature { get; set; }
        public double MinTemperature { get; set; }
        public string Condition { get; set; } = "";
    }
}
