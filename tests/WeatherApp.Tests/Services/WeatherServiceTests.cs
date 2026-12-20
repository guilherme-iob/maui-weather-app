using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using WeatherApp.Core.Interfaces;
using WeatherApp.Core.Models;
using WeatherApp.Core.Services;

namespace WeatherApp.Tests.Services
{
    public class WeatherServiceTests
    {
        private sealed class FakeApiKeyProvider : IOpenWeatherApiKeyProvider
        {
            public Task<string> GetOpenWeatherApiKeyAsync(CancellationToken cancellationToken = default)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.FromResult("fake-api-key");
            }
        }

        private sealed class FakeHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

            public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler)
            {
                _handler = handler;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.FromResult(_handler(request));
            }
        }

        [Fact]
        public async Task GetWeatherAsync_ReturnsWeatherData_WhenResponseIsValid()
        {
            string json = """
                {
                    "weather": [
                        {
                            "id": 800,
                            "main": "Clear",
                            "description": "céu limpo",
                            "icon": "01d"
                        }
                    ],
                    "main": {
                        "temp": 25.5,
                        "feels_like": 26.0,
                        "temp_min": 23.0,
                        "temp_max": 28.0
                    }
                }
                """;

            using var client = new HttpClient(new FakeHttpMessageHandler(request =>
            {
                Assert.Equal(HttpMethod.Get, request.Method);
                Assert.Contains("q=Caxias%20do%20Sul", request.RequestUri!.Query);

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
            }));

            var service = new WeatherService(client, new FakeApiKeyProvider());

            WeatherData result = await service.GetWeatherAsync("Caxias do Sul", TestContext.Current.CancellationToken);

            WeatherData expected = new(25.5, 26.0, 23.0, 28.0, 800, "céu limpo", "01d");

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(HttpStatusCode.Unauthorized)]
        [InlineData(HttpStatusCode.NotFound)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task GetWeatherAsync_ThrowsHttpRequestException_WhenRequestFails(HttpStatusCode statusCode)
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ => new HttpResponseMessage(statusCode)));

            var service = new WeatherService(client, new FakeApiKeyProvider());

            var exception = await Assert.ThrowsAsync<HttpRequestException>(() => service.GetWeatherAsync("Caxias do Sul", TestContext.Current.CancellationToken));

            Assert.Equal<HttpStatusCode?>(statusCode, exception.StatusCode);
        }

        [Theory]
        [InlineData("invalid-json")]
        [InlineData("{}")]
        [InlineData("{\"weather\":[{\"id\":800,\"description\":\"céu limpo\",\"icon\":\"01d\"}],\"main\":{\"feels_like\":26,\"temp_min\":23,\"temp_max\":28}}")]
        public async Task GetWeatherAsync_ThrowsJsonException_WhenResponseIsInvalid(string json)
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                }));

            var service = new WeatherService(client, new FakeApiKeyProvider());

            await Assert.ThrowsAnyAsync<JsonException>(() => service.GetWeatherAsync("Caxias do Sul", TestContext.Current.CancellationToken));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetWeatherAsync_ThrowsArgumentException_WhenCityIsInvalid(string cityName)
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ => throw new InvalidOperationException("Não deveria realizar uma requisição.")));

            var service = new WeatherService(client, new FakeApiKeyProvider());

            await Assert.ThrowsAsync<ArgumentException>(() => service.GetWeatherAsync(cityName, TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task GetWeatherAsync_ThrowsOperationCanceledException_WhenCanceled()
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ => throw new InvalidOperationException("Não deveria realizar uma requisição.")));

            var service = new WeatherService(client, new FakeApiKeyProvider());

            var cancellationToken = new CancellationToken(true);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.GetWeatherAsync("Caxias do Sul", cancellationToken));
        }

        [Fact]
        public async Task GetWeatherAsync_ReturnsWeatherData_WhenCoordinatesAreValid()
        {
            string json = """
            {
                "weather": [
                    {
                        "id": 800,
                        "description": "céu limpo",
                        "icon": "01d"
                    }
                ],
                "main": {
                    "temp": 25.5,
                    "feels_like": 26.0,
                    "temp_min": 23.0,
                    "temp_max": 28.0
                }
            }
            """;

            using var client = new HttpClient(new FakeHttpMessageHandler(request =>
            {
                Assert.Equal(HttpMethod.Get, request.Method);
                Assert.Contains("lat=-29.1678", request.RequestUri!.Query);
                Assert.Contains("lon=-51.1794", request.RequestUri.Query);

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
            }));

            var service = new WeatherService(client, new FakeApiKeyProvider());

            var result = await service.GetWeatherAsync(-29.1678, -51.1794, TestContext.Current.CancellationToken);

            WeatherData expected = new(25.5, 26.0, 23.0, 28.0, 800, "céu limpo", "01d");

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(-91, 0, "latitude")]
        [InlineData(91, 0, "latitude")]
        [InlineData(0, -181, "longitude")]
        [InlineData(0, 181, "longitude")]
        [InlineData(double.NaN, 0, "latitude")]
        [InlineData(0, double.NaN, "longitude")]
        public async Task GetWeatherAsync_ThrowsArgumentOutOfRangeException_WhenCoordinatesAreInvalid(double latitude, double longitude, string parameterName)
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ => throw new InvalidOperationException("Não deveria realizar uma requisição.")));

            var service = new WeatherService(client, new FakeApiKeyProvider());

            var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetWeatherAsync(latitude, longitude, TestContext.Current.CancellationToken));

            Assert.Equal(parameterName, exception.ParamName);
        }
    }
}
