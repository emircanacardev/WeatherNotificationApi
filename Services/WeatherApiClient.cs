using System.Text.Json;
using WeatherNotificationApi.DTOs;
using WeatherNotificationApi.Models;

namespace WeatherNotificationApi.Services
{
    public class WeatherApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WeatherApiClient> _logger;

        public WeatherApiClient(HttpClient httpClient, ILogger<WeatherApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<WeatherRequest?> GetWeatherAsync(NotificationOption notification)
        {
            try
            {
                var city = notification.City;
                var currentResponse = await _httpClient.GetAsync($"https://localhost:7266/{city}/current/");
                var forecastResponse = await _httpClient.GetAsync($"https://localhost:7266/{city}/forecast/1");

                currentResponse.EnsureSuccessStatusCode();
                forecastResponse.EnsureSuccessStatusCode();

                var currentJson = await currentResponse.Content.ReadAsStringAsync();
                var forecastJson = await forecastResponse.Content.ReadAsStringAsync();
                _logger.LogInformation("CONTROL: {controlData} ", forecastJson);

                var currentData = JsonSerializer.Deserialize<CurrentWeatherRequest>(currentJson);
                var forecastData = JsonSerializer.Deserialize<List<ForecastWeatherRequest>>(forecastJson);

                var firstForecast = forecastData?.FirstOrDefault();

                var combined = new WeatherRequest
                {
                    Date = firstForecast.Date,
                    MaxTempC = firstForecast.MaxTempC,
                    AvgTempC = firstForecast.AvgTempC,
                    MinTempC = firstForecast.MinTempC,

                    ConditionCode = currentData.ConditionCode,
                    ConditionIcon = currentData.ConditionIcon,
                    City = currentData.City,
                    LocalTime = currentData.LocalTime,
                    TemperatureC = currentData.TemperatureC,
                    FeelsLikeC = currentData.FeelsLikeC,
                    Condition = currentData.Condition,
                    Humidity = currentData.Humidity
                };

                return combined;
            }
            catch (Exception ex)
            {
                _logger.LogInformation("CONTROL: {controlData} ", ex);
                return null;
            }
        }
    }
}
