using System.Text.Json;
using WeatherApp.Core.DTOs.OpenWeather;
using WeatherApp.Core.Interfaces;
using WeatherApp.Core.Models;

namespace WeatherApp.Core.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient httpClient;
        private readonly IOpenWeatherApiKeyProvider _apiKeyProvider;

        public WeatherService(HttpClient httpClient, IOpenWeatherApiKeyProvider apiKeyProvider)
        {
            this.httpClient = httpClient;
            this._apiKeyProvider = apiKeyProvider;
        }

        public async Task<WeatherData> GetWeatherAsync(string cityName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(cityName))
            {
                throw new ArgumentException("Nome de cidade inválido.", nameof(cityName));
            }

            string apiKey = await _apiKeyProvider.GetOpenWeatherApiKeyAsync(cancellationToken);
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
