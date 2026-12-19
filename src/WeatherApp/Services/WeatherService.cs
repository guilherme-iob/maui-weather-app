using System.Text.Json;
using WeatherApp.Configuration;
using WeatherApp.DTOs.OpenWeather;
using WeatherApp.Interfaces;
using WeatherApp.Core.Models;

namespace WeatherApp.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient httpClient;

        public WeatherService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<WeatherData> GetWeatherAsync(string cityName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(cityName))
            {
                throw new ArgumentException("Nome de cidade inválido.", nameof(cityName));
            }

            string apiKey = await ApiConfiguration.GetOpenWeatherApiKeyAsync();
            string city = Uri.EscapeDataString(cityName.Trim());

            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric&lang=pt";

            using HttpResponseMessage response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync(cancellationToken);
            
            var dto = JsonSerializer.Deserialize<OpenWeatherResponseDto>(json);
            var condition = dto?.Weather?.FirstOrDefault();

            if(dto?.Main is not { } main || condition is null || 
                string.IsNullOrWhiteSpace(condition?.Description) ||
                string.IsNullOrWhiteSpace(condition?.Icon))
            {
                throw new JsonException("Resposta inválida.");
            }

            return new WeatherData(
                 Temperature: main.Temperature,
                 FeelsLike: main.FeelsLike,
                 MinTemperature: main.MinTemperature,
                 MaxTemperature: main.MaxTemperature,
                 ConditionId: condition.Id,
                 Description: condition.Description ?? string.Empty,
                 IconCode: condition.Icon ?? string.Empty
             );
        }
    }
}
