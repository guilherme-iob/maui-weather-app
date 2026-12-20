using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherApp.Core.Helpers
{
    public static class CityTimeHelper
    {
        public static DateTimeOffset? GetLocalTime(string? timeZoneId, DateTimeOffset utcTime)
        {
            if (string.IsNullOrWhiteSpace(timeZoneId)) return null;

            if (!TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZone))
            {
                return null;
            }

            return TimeZoneInfo.ConvertTime(utcTime, timeZone);
        }
    }
}
