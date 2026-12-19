using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherApp.Core.Interfaces
{
    public interface IOpenWeatherApiKeyProvider
    {
        Task<string> GetOpenWeatherApiKeyAsync(CancellationToken cancellationToken = default);
    }
}
