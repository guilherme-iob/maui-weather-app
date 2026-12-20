using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WeatherApp.Core.DTOs.OpenMeteo
{
    public class GeocodingResponseDto
    {
        [JsonPropertyName("results")]
        public List<GeocodingLocationDto>? Results { get; set; }
    }

    public class GeocodingLocationDto
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("admin1")]
        public string? Region { get; set; }

        [JsonPropertyName("admin2")]
        public string? Subregion { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("country_code")]
        public string? CountryCode { get; set; }

        [JsonPropertyName("latitude")]
        public double? Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double? Longitude { get; set; }

        [JsonPropertyName("timezone")]
        public string? TimezoneId { get; set; }
    }
}
