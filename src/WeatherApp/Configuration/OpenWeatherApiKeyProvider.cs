using System.Text.Json;
using WeatherApp.Core.Interfaces;

namespace WeatherApp.Configuration
{
    public class OpenWeatherApiKeyProvider : IOpenWeatherApiKeyProvider
    {
        public async Task<string> GetOpenWeatherApiKeyAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var stream = await FileSystem.OpenAppPackageFileAsync("secrets.json");

            using var document = await JsonDocument.ParseAsync(
                stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("OpenWeatherApiKey", out var property) ||
                property.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(property.GetString()))
            {
                throw new InvalidOperationException("Chave OpenWeather API não encontrada.");
            }

            return property.GetString()!;
        }
    }
}
