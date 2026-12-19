using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherApp.Core.Helpers
{
    public class CityNameNormalizer
    {
        public static string Normalize(string? cityName)
        {
            return string.Join(" ", (cityName ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
