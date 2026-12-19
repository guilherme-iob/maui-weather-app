using System;
using System.Collections.Generic;
using System.Text;
using WeatherApp.Core.Helpers;
using WeatherApp.Core.Models;

namespace WeatherApp.Tests.Helpers
{
    public class WeatherIconMapperTests
    {
        [Theory]
        [InlineData(800, "01d", "sol.png")]
        [InlineData(800, "01n", "lua.png")]
        [InlineData(801, "02d", "pouco_nublado.png")]
        [InlineData(801, "02n", "noite_nublada.png")]
        [InlineData(802, "03d", "nublado.png")]
        [InlineData(802, "03n", "nublado.png")]
        [InlineData(804, "04d", "nublado.png")]
        [InlineData(804, "04n", "nublado.png")]
        [InlineData(520, "09d", "chuva.png")]
        [InlineData(520, "09n", "chuva.png")]
        [InlineData(500, "10d", "chuva.png")]
        [InlineData(500, "10n", "chuva.png")]
        [InlineData(200, "11d", "tempestade.png")]
        [InlineData(200, "11n", "tempestade.png")]
        [InlineData(600, "13d", "neve.png")]
        [InlineData(600, "13n", "neve.png")]
        [InlineData(701, "50d", "neblina.png")]
        [InlineData(701, "50n", "neblina.png")]
        public void GetImage_ReturnsExpectedIcon(int conditionId, string iconCode, string expectedImage)
        {
            // Arrange
            WeatherData weather = new(20, 20, 18, 22, conditionId, "Condição de teste", iconCode);

            // Act
            string result = WeatherIconMapper.GetImage(weather);

            // Assert
            Assert.Equal(expectedImage, result);
        }

        [Theory]
        [InlineData(299, "chuva.png")]
        [InlineData(300, "chuvisco.png")]
        [InlineData(321, "chuvisco.png")]
        [InlineData(399, "chuvisco.png")]
        [InlineData(400, "chuva.png")]
        public void GetImage_HandlesDrizzleConditionRange(int conditionId, string expectedImage)
        {
            // Arrange
            WeatherData weather = new(20, 20, 18, 22, conditionId, "Condição de teste", "09d");

            // Act
            string result = WeatherIconMapper.GetImage(weather);

            // Assert
            Assert.Equal(expectedImage, result);
        }

        [Fact]
        public void GetImage_ReturnsEmptyString_WhenIconCodeIsUnknown()
        {
            // Arrange
            WeatherData weather = new(20, 20, 18, 22, 800, "Condição de teste", "unknown");

            // Act
            string result = WeatherIconMapper.GetImage(weather);

            // Assert
            Assert.Equal(string.Empty, result);
        }
    }
}
