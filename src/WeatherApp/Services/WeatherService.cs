using System.Text.Json;
using WeatherApp.Configuration;
using WeatherApp.Interfaces;
using WeatherApp.Models.OpenWeatherAPI;

namespace WeatherApp.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient httpClient;

        public WeatherService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<OpenWeatherAPIResponse> GetWeatherAsync(string cityName, CancellationToken cancellationToken = default)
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
            return JsonSerializer.Deserialize<OpenWeatherAPIResponse>(json) ?? throw new JsonException("Resposta Inválida da OpenWeather API");

        }
    }
}
