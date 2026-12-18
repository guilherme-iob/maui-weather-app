using WeatherApp.Models.OpenWeatherAPI;

namespace WeatherApp.Interfaces
{
    public interface IWeatherService
    {
        Task<OpenWeatherAPIResponse> GetWeatherAsync(string cityName, CancellationToken cancellationToken = default);
    }
}
