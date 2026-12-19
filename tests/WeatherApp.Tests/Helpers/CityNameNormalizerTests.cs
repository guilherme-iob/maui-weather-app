using System;
using System.Collections.Generic;
using System.Text;
using WeatherApp.Core.Helpers;

namespace WeatherApp.Tests.Helpers
{
    public class CityNameNormalizerTests
    {
        [Theory]
        [InlineData(null, "")]
        [InlineData("", "")]
        [InlineData("   ", "")]
        [InlineData("Caxias do Sul", "Caxias do Sul")]
        [InlineData("  Caxias do Sul  ", "Caxias do Sul")]
        [InlineData("Caxias   do   Sul", "Caxias do Sul")]
        [InlineData("Porto\tAlegre", "Porto Alegre")]
        [InlineData("São  Paulo", "São Paulo")]
        [InlineData("porto alegre", "porto alegre")]
        [InlineData("Porto\nAlegre", "Porto Alegre")]
        public void Normalize_ReturnsExpectedCityName(string? input, string expected)
        {
            // Act
            string result = CityNameNormalizer.Normalize(input);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
