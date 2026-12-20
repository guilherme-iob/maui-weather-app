using System;
using System.Collections.Generic;
using System.Text;
using WeatherApp.Core.Models;

namespace WeatherApp.Models
{
    public record SavedCity(
        string CityName,
        CityLocation? Location = null
        );
}
