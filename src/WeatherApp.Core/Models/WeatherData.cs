using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherApp.Core.Models
{
    public record WeatherData(
        double Temperature,
        double FeelsLike,
        double MinTemperature,
        double MaxTemperature,
        int ConditionId,
        string Description,
        string IconCode
    );
}
