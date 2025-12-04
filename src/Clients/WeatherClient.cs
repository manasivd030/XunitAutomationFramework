using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MyAutomationFramework.Models;

namespace MyAutomationFramework.Clients
{
    public class WeatherClient
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl;

        public WeatherClient(HttpClient client, string baseUrl)
        {
            _client = client;
            _baseUrl = baseUrl;
        }

        public async Task<WeatherResponse> GetWeather(string city)
        {
            var response = await _client.GetAsync(_baseUrl + "?city=" + city);
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<WeatherResponse>(json);
        }
    }
}
