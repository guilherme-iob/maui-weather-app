using System.Text.Json.Serialization;

namespace WeatherApp.DTOs.OpenWeather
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
        public double Temperature { get; set; }
        [JsonPropertyName("feels_like")]
        public double FeelsLike { get; set; }
        [JsonPropertyName("temp_min")]
        public double MinTemperature { get; set; }
        [JsonPropertyName("temp_max")]
        public double MaxTemperature { get; set; }
    }

}
