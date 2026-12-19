using System.Text.Json.Serialization;

namespace WeatherApp.Core.DTOs.OpenWeather
{
    public class OpenWeatherResponseDto
    {
        [JsonPropertyName("weather")]
        public List<WeatherConditionDto>? Weather { get; set; }

        [JsonPropertyName("main")]
        public WeatherTemperatureDto? Main { get; set; }
    }

    public class WeatherConditionDto
    {
        [JsonPropertyName("id")]
        [JsonRequired]
        public int Id { get; set; }

        [JsonPropertyName("main")]
        public string? Main { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("icon")]
        public string? Icon { get; set; }
    }

    public class WeatherTemperatureDto
    {
        [JsonPropertyName("temp")]
        [JsonRequired]
        public double Temperature { get; set; }
        [JsonPropertyName("feels_like")]
        [JsonRequired]
        public double FeelsLike { get; set; }
        [JsonPropertyName("temp_min")]
        [JsonRequired]
        public double MinTemperature { get; set; }
        [JsonPropertyName("temp_max")]
        [JsonRequired]
        public double MaxTemperature { get; set; }
    }

}
