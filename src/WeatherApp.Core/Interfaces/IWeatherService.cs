using WeatherApp.Core.Models;

namespace WeatherApp.Core.Interfaces
{
    public interface IWeatherService
    {
        Task<WeatherData> GetWeatherAsync(string cityName, CancellationToken cancellationToken = default);
    }
}
