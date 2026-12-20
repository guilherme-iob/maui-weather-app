using System;
using System.Collections.Generic;
using System.Text;
using WeatherApp.Core.Helpers;

namespace WeatherApp.Tests.Helpers
{
    public class CityTimeHelperTests
    {
        [Theory]
        [InlineData("America/Sao_Paulo", 1, 9, -3)]
        [InlineData("Europe/Paris", 1, 13, 1)]
        [InlineData("Europe/Paris", 7, 14, 2)]
        [InlineData("America/New_York", 1, 7, -5)]
        [InlineData("America/New_York", 7, 8, -4)]
        [InlineData("Asia/Tokyo", 1, 21, 9)]
        public void GetLocalTime_ReturnsCorrectTime(string timeZoneId, int month, int expectedHour, int expectedOffset)
        {
            DateTimeOffset utcTime = new(2026, month, 15, 12, 30, 0, TimeSpan.Zero);

            var result = CityTimeHelper.GetLocalTime(timeZoneId, utcTime);

            Assert.NotNull(result);
            Assert.Equal(expectedHour, result.Value.Hour);
            Assert.Equal(30, result.Value.Minute);
            Assert.Equal(TimeSpan.FromHours(expectedOffset), result.Value.Offset);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("Invalid/Timezone")]
        public void GetLocalTime_ReturnsNull_WhenTimeZoneIsInvalid(string? timeZoneId)
        {
            var result = CityTimeHelper.GetLocalTime(timeZoneId, DateTimeOffset.UtcNow);

            Assert.Null(result);
        }
    }
}
