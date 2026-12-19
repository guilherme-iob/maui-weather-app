using WeatherApp.DTOs.OpenWeather;
using WeatherApp.Core.Models;

namespace WeatherApp.Interfaces
{
    public interface IWeatherService
    {
        Task<WeatherData> GetWeatherAsync(string cityName, CancellationToken cancellationToken = default);
    }
}
