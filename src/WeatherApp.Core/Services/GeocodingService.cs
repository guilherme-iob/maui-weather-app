using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using WeatherApp.Core.DTOs.OpenMeteo;
using WeatherApp.Core.Interfaces;
using WeatherApp.Core.Models;

namespace WeatherApp.Core.Services
{
    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;

        public GeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IReadOnlyList<CityLocation>> SearchCitiesAsync(string query, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 3)
            {
                return Array.Empty<CityLocation>();
            }

            string city = Uri.EscapeDataString(query.Trim());

            string url = $"https://geocoding-api.open-meteo.com/v1/search?name={city}&count=5&language=pt&format=json";

            using HttpResponseMessage response = await _httpClient.GetAsync(url, cancellationToken);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync(cancellationToken);

            var dto = JsonSerializer.Deserialize<GeocodingResponseDto>(json) ?? throw new JsonException("Resposta inválida.");

            List<CityLocation> cities = new();

            if (dto.Results is null) return cities;

            foreach (var result in dto.Results)
            {
                if (result.Id is not int id ||
                    string.IsNullOrWhiteSpace(result.Name) ||
                    result.Latitude is not double latitude ||
                    result.Longitude is not double longitude)
                {
                    continue;
                }

                cities.Add(new CityLocation(
                    Id: id,
                    Name: result.Name,
                    Region: result.Region ?? string.Empty,
                    Country: result.Country ?? result.CountryCode ?? string.Empty,
                    Latitude: latitude,
                    Longitude: longitude,
                    TimezoneId: result.TimezoneId,
                    Subregion: result.Subregion
                ));
            }

            return cities;
        }
    }
}
