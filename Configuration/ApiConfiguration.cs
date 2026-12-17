using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace WeatherApp.Configuration
{
    public static class ApiConfiguration
    {
        public static async Task<string> GetOpenWeatherApiKeyAsync()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("secrets.json");
            using var document = await JsonDocument.ParseAsync(stream);

            string? apiKey = document.RootElement.GetProperty("OpenWeatherApiKey").GetString();

            if(string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Chave OpenWeather API não encontrada");
            
            return apiKey;
        }
    }
}
