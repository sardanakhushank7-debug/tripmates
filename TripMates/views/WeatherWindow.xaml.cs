
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TripMates.Models;
using TripMates.Services;

namespace TripMates.Views
{
    public partial class WeatherWindow : Window
    {
        private readonly WeatherService _weatherService = new WeatherService();

        public WeatherWindow(string destination)
        {
            InitializeComponent();

            // Start with the destination saved in the selected trip.
            CityBox.Text = destination;
        }

        private async void SearchWeatherButton_Click(
            object sender, RoutedEventArgs e)
        {
            string city = CityBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(city))
            {
                MessageBox.Show("Please enter a city name.");
                return;
            }

            try
            {
                // Show a loading message while the API request runs.
                StatusText.Text = "Loading weather information...";
                ForecastPanel.Children.Clear();

                var report = await _weatherService.GetWeatherAsync(city);

                // Display current weather.
                LocationText.Text = report.Location;
                TemperatureText.Text = $"{report.Temperature:0}°C";
                ConditionText.Text = report.Condition;
                FeelsLikeText.Text = $"Feels like: {report.FeelsLike:0}°C";
                HumidityText.Text = $"Humidity: {report.Humidity}%";
                WindText.Text = $"Wind speed: {report.WindSpeed:0} km/h";

                // Display each forecast day.
                foreach (DailyForecast day in report.Forecast)
                {
                    StackPanel dayPanel = new StackPanel
                    {
                        Margin = new Thickness(0, 8, 0, 8)
                    };

                    TextBlock dateText = new TextBlock
                    {
                        Text = day.Date,
                        FontWeight = FontWeights.Bold,
                        FontSize = 15,
                        Foreground = Brushes.DarkSlateBlue
                    };

                    TextBlock detailsText = new TextBlock
                    {
                        Text = $"{day.Condition} | High: {day.MaxTemperature:0}°C | Low: {day.MinTemperature:0}°C",
                        FontSize = 14,
                        Margin = new Thickness(0, 4, 0, 0),
                        TextWrapping = TextWrapping.Wrap
                    };

                    dayPanel.Children.Add(dateText);
                    dayPanel.Children.Add(detailsText);

                    ForecastPanel.Children.Add(dayPanel);

                    ForecastPanel.Children.Add(new Separator
                    {
                        Margin = new Thickness(0, 5, 0, 5)
                    });
                }

                StatusText.Text = "Weather information loaded successfully.";
            }
            catch (Exception ex)
            {
                // Show a helpful message if the API or internet connection fails.
                StatusText.Text = "Unable to load weather information.";
                MessageBox.Show(
                    "Could not get weather information.\n\n" + ex.Message,
                    "Weather Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}
