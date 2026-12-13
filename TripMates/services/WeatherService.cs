
using System.Net.Http;
using System.Text.Json;
using TripMates.Models;

namespace TripMates.Services
{
    // Gets location coordinates and weather information from Open-Meteo.
    public class WeatherService
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<WeatherReport> GetWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new Exception("Please enter a city name.");

            // First, convert the city name into latitude and longitude.
            string locationUrl =
                "https://geocoding-api.open-meteo.com/v1/search?name=" +
                Uri.EscapeDataString(city) +
                "&count=1&language=en&format=json";

            using HttpResponseMessage locationResponse =
                await client.GetAsync(locationUrl);

            locationResponse.EnsureSuccessStatusCode();

            using JsonDocument locationJson =
                JsonDocument.Parse(await locationResponse.Content.ReadAsStringAsync());

            if (!locationJson.RootElement.TryGetProperty("results", out JsonElement results)
                || results.GetArrayLength() == 0)
            {
                throw new Exception("City not found. Try another city name.");
            }

            JsonElement location = results[0];

            double latitude = location.GetProperty("latitude").GetDouble();
            double longitude = location.GetProperty("longitude").GetDouble();

            string locationName = location.GetProperty("name").GetString() ?? city;

            if (location.TryGetProperty("admin1", out JsonElement region))
                locationName += ", " + region.GetString();

            if (location.TryGetProperty("country", out JsonElement country))
                locationName += ", " + country.GetString();

            // Request current weather and a three-day forecast.
            string weatherUrl =
                $"https://api.open-meteo.com/v1/forecast" +
                $"?latitude={latitude}&longitude={longitude}" +
                "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m" +
                "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
                "&forecast_days=3&timezone=auto";

            using HttpResponseMessage weatherResponse =
                await client.GetAsync(weatherUrl);

            weatherResponse.EnsureSuccessStatusCode();

            using JsonDocument weatherJson =
                JsonDocument.Parse(await weatherResponse.Content.ReadAsStringAsync());

            JsonElement current =
                weatherJson.RootElement.GetProperty("current");

            var report = new WeatherReport
            {
                Location = locationName,
                Temperature = current.GetProperty("temperature_2m").GetDouble(),
                FeelsLike = current.GetProperty("apparent_temperature").GetDouble(),
                Humidity = current.GetProperty("relative_humidity_2m").GetInt32(),
                WindSpeed = current.GetProperty("wind_speed_10m").GetDouble(),
                Condition = GetWeatherDescription(
                    current.GetProperty("weather_code").GetInt32())
            };

            // Read the three daily forecast entries.
            JsonElement daily =
                weatherJson.RootElement.GetProperty("daily");

            JsonElement dates = daily.GetProperty("time");
            JsonElement maxTemps = daily.GetProperty("temperature_2m_max");
            JsonElement minTemps = daily.GetProperty("temperature_2m_min");
            JsonElement codes = daily.GetProperty("weather_code");

            for (int i = 0; i < dates.GetArrayLength(); i++)
            {
                report.Forecast.Add(new DailyForecast
                {
                    Date = dates[i].GetString() ?? "",
                    MaxTemperature = maxTemps[i].GetDouble(),
                    MinTemperature = minTemps[i].GetDouble(),
                    Condition = GetWeatherDescription(codes[i].GetInt32())
                });
            }

            return report;
        }

        // Converts Open-Meteo weather codes into readable descriptions.
        private static string GetWeatherDescription(int code)
        {
            return code switch
            {
                0 => "Clear sky",
                1 => "Mainly clear",
                2 => "Partly cloudy",
                3 => "Overcast",
                45 or 48 => "Fog",
                51 or 53 or 55 => "Drizzle",
                56 or 57 => "Freezing drizzle",
                61 or 63 or 65 => "Rain",
                66 or 67 => "Freezing rain",
                71 or 73 or 75 => "Snowfall",
                77 => "Snow grains",
                80 or 81 or 82 => "Rain showers",
                85 or 86 => "Snow showers",
                95 => "Thunderstorm",
                96 or 99 => "Thunderstorm with hail",
                _ => "Unknown conditions"
            };
        }
    }
}
