using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherApp.Core.Models
{
    public record CityLocation(
        int Id,
        string Name,
        string Region,
        string Country,
        double Latitude,
        double Longitude,
        string? TimezoneId,
        string? Subregion = null
    );
}
