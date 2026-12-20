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

            string city = Uri.EscapeDataString(cityName.Trim());

            return await GetWeatherByQueryAsync($"q={city}", cancellationToken);
        }

        public async Task<WeatherData> GetWeatherAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
        {
            if(!(latitude >= -90 && latitude <= 90))
            {
                throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude deve estar entre -90 e 90.");
            }

            if(!(longitude >= -180 && longitude <= 180))
            {
                throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude deve estar entre -180 e 180.");
            }

            string query = FormattableString.Invariant($"lat={latitude}&lon={longitude}");

            return await GetWeatherByQueryAsync(query, cancellationToken);
        }

        private async Task<WeatherData> GetWeatherByQueryAsync(string query, CancellationToken cancellationToken)
        {
            string apiKey = await _apiKeyProvider.GetOpenWeatherApiKeyAsync(cancellationToken);

            string url = $"https://api.openweathermap.org/data/2.5/weather?{query}&appid={apiKey}&units=metric&lang=pt";

            using HttpResponseMessage response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync(cancellationToken);

            var dto = JsonSerializer.Deserialize<OpenWeatherResponseDto>(json);
            var condition = dto?.Weather?.FirstOrDefault();

            if (dto?.Main is not { } main || condition is null ||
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
