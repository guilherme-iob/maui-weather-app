using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using WeatherApp.Core.Models;
using WeatherApp.Core.Services;

namespace WeatherApp.Tests.Services
{
    public class GeocodingServiceTests
    {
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
        public async Task SearchCitiesAsync_ReturnsCities_WhenResponseIsValid()
        {
            string json = """
                {
                    "results": [
                        {
                            "id": 1,
                            "name": "Paris",
                            "admin1": "Île-de-France",
                            "country": "França",
                            "latitude": 48.8566,
                            "longitude": 2.3522,
                            "timezone": "Europe/Paris"
                        },
                        {
                            "id": 2,
                            "name": "Paris",
                            "admin1": "Texas",
                            "country": "Estados Unidos",
                            "latitude": 33.6609,
                            "longitude": -95.5555,
                            "timezone": "America/Chicago"
                        }
                    ]
                }
                """;

            using var client = new HttpClient(new FakeHttpMessageHandler(request =>
            {
                Assert.Equal(HttpMethod.Get, request.Method);
                Assert.Contains("name=Paris", request.RequestUri!.Query);
                Assert.Contains("count=5", request.RequestUri.Query);
                Assert.Contains("language=pt", request.RequestUri.Query);

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
            }));

            var service = new GeocodingService(client);

            var result = await service.SearchCitiesAsync("Paris", TestContext.Current.CancellationToken);

            CityLocation firstCity = new(1, "Paris", "Île-de-France", "França", 48.8566, 2.3522, "Europe/Paris");
            CityLocation secondCity = new(2, "Paris", "Texas", "Estados Unidos", 33.6609, -95.5555, "America/Chicago");

            Assert.Collection(result,
                city => Assert.Equal(firstCity, city),
                city => Assert.Equal(secondCity, city));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("P")]
        [InlineData("Pa")]
        public async Task SearchCitiesAsync_ReturnsEmpty_WhenQueryIsInvalid(string query)
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ =>
                throw new InvalidOperationException("Não deveria realizar uma requisição.")));

            var service = new GeocodingService(client);

            var result = await service.SearchCitiesAsync(query, TestContext.Current.CancellationToken);

            Assert.Empty(result);
        }

        [Fact]
        public async Task SearchCitiesAsync_EncodesQuery_WhenCityNameContainsSpaces()
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(request =>
            {
                Assert.Contains("name=Caxias%20do%20Sul", request.RequestUri!.Query);

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{}", Encoding.UTF8, "application/json")
                };
            }));

            var service = new GeocodingService(client);

            await service.SearchCitiesAsync("Caxias do Sul", TestContext.Current.CancellationToken);
        }

        [Theory]
        [InlineData("{}")]
        [InlineData("{\"results\":[]}")]
        [InlineData("{\"results\":null}")]
        public async Task SearchCitiesAsync_ReturnsEmpty_WhenNoCitiesAreFound(string json)
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                }));

            var service = new GeocodingService(client);

            var result = await service.SearchCitiesAsync("Paris", TestContext.Current.CancellationToken);

            Assert.Empty(result);
        }

        [Fact]
        public async Task SearchCitiesAsync_HandlesMissingOptionalFields()
        {
            string json = """
                {
                    "results": [
                        {
                            "id": 1,
                            "name": "Paris",
                            "country_code": "FR",
                            "latitude": 48.8566,
                            "longitude": 2.3522
                        }
                    ]
                }
                """;

            using var client = new HttpClient(new FakeHttpMessageHandler(_ =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                }));

            var service = new GeocodingService(client);

            var result = await service.SearchCitiesAsync("Paris", TestContext.Current.CancellationToken);

            CityLocation city = Assert.Single(result);

            Assert.Equal(string.Empty, city.Region);
            Assert.Equal("FR", city.Country);
            Assert.Null(city.TimezoneId);
        }

        [Theory]
        [InlineData("{\"name\":\"Paris\",\"latitude\":48.8566,\"longitude\":2.3522}")]
        [InlineData("{\"id\":1,\"latitude\":48.8566,\"longitude\":2.3522}")]
        [InlineData("{\"id\":1,\"name\":\"Paris\",\"longitude\":2.3522}")]
        [InlineData("{\"id\":1,\"name\":\"Paris\",\"latitude\":48.8566}")]
        public async Task SearchCitiesAsync_IgnoresCities_WhenRequiredFieldsAreMissing(string cityJson)
        {
            string json = "{\"results\":[" + cityJson + "]}";

            using var client = new HttpClient(new FakeHttpMessageHandler(_ =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                }));

            var service = new GeocodingService(client);

            var result = await service.SearchCitiesAsync("Paris", TestContext.Current.CancellationToken);

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest)]
        [InlineData(HttpStatusCode.TooManyRequests)]
        [InlineData(HttpStatusCode.InternalServerError)]
        public async Task SearchCitiesAsync_ThrowsHttpRequestException_WhenRequestFails(HttpStatusCode statusCode)
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ =>
                new HttpResponseMessage(statusCode)));

            var service = new GeocodingService(client);

            var exception = await Assert.ThrowsAsync<HttpRequestException>(() =>
                service.SearchCitiesAsync("Paris", TestContext.Current.CancellationToken));

            Assert.Equal<HttpStatusCode?>(statusCode, exception.StatusCode);
        }

        [Theory]
        [InlineData("invalid-json")]
        [InlineData("null")]
        public async Task SearchCitiesAsync_ThrowsJsonException_WhenResponseIsInvalid(string json)
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ =>
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                }));

            var service = new GeocodingService(client);

            await Assert.ThrowsAnyAsync<JsonException>(() =>
                service.SearchCitiesAsync("Paris", TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task SearchCitiesAsync_ThrowsOperationCanceledException_WhenCanceled()
        {
            using var client = new HttpClient(new FakeHttpMessageHandler(_ =>
                throw new InvalidOperationException("Não deveria realizar uma requisição.")));

            var service = new GeocodingService(client);

            var cancellationToken = new CancellationToken(true);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                service.SearchCitiesAsync("Paris", cancellationToken));
        }
    }
}
