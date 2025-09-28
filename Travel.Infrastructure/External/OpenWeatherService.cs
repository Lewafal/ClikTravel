using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Travel.Application.Contracts.External;

namespace Travel.Infrastructure.External
{
    public class OpenWeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public OpenWeatherService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Weather:ApiKey"] ?? throw new ArgumentNullException("Weather API key not configured");
        }

        public async Task<WeatherResult> GetWeatherAsync(string city)
        {
            var response = await _httpClient.GetAsync(
                $"data/2.5/weather?q={city}&appid={_apiKey}&units=metric&lang=fr");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            return new WeatherResult
            {
                City = root.GetProperty("name").GetString() ?? "",
                Temperature = root.GetProperty("main").GetProperty("temp").GetDouble(),
                Description = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? ""
            };
        }
    }
}
