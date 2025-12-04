using Xunit;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using MyAutomationFramework.Clients;
using MyAutomationFramework.Models;
using MyAutomationFramework.Config;
using MyAutomationFramework.Utils;

namespace MyAutomationFramework.Tests
{
    public class WeatherClientTests
    {
        [Fact]
        public async Task TestWeatherClient()
        {
            var config = PropertyReader.LoadEmbedded("AppConfig.properties");


            var baseUrl = config["baseUrl"];

            var expected = new WeatherResponse { City = "Oslo", Temperature = 10 };
            var json = JsonSerializer.Serialize(expected);

            var fakeResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            };

            var handler = new FakeHttpMessageHandler(fakeResponse);
            var client = new WeatherClient(new HttpClient(handler), baseUrl);

            var result = await client.GetWeather("Oslo");

            Assert.Equal("Oslo", result.City);
            Assert.Equal(10, result.Temperature);
        }
    }
}
