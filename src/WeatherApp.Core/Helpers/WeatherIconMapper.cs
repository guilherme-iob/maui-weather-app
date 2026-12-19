using System;
using System.Collections.Generic;
using System.Text;
using WeatherApp.Core.Models;

namespace WeatherApp.Core.Helpers
{
    public static class WeatherIconMapper
    {
        public static string GetImage(WeatherData weather)
        {
            if (weather.ConditionId is >= 300 and < 400)
                return "chuvisco.png";

            return weather.IconCode switch
            {
                "01d" => "sol.png",
                "01n" => "lua.png",
                "02d" => "pouco_nublado.png",
                "02n" => "noite_nublada.png",
                "03d" or "03n" or "04d" or "04n" => "nublado.png",
                "09d" or "09n" or "10d" or "10n" => "chuva.png",
                "11d" or "11n" => "tempestade.png",
                "13d" or "13n" => "neve.png",
                "50d" or "50n" => "neblina.png",
                _ => string.Empty
            };
        }
    }
}
