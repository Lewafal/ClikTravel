using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Travel.Application.Contracts.External;

namespace Travel.Infrastructure.External
{
    public class AviationStackService : IFlightService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public AviationStackService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Flights:ApiKey"] ?? throw new ArgumentNullException("Flights API key not configured");
        }

        public async Task<IEnumerable<FlightResult>> GetFlightsByDepartureAsync(string iataCode)
        {
            var response = await _httpClient.GetAsync($"flights?access_key={_apiKey}&dep_iata={iataCode}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);

            var results = new List<FlightResult>();

            foreach (var item in doc.RootElement.GetProperty("data").EnumerateArray())
            {
                results.Add(new FlightResult
                {
                    FlightNumber = item.GetProperty("flight").GetProperty("number").GetString() ?? "",
                    Airline = item.GetProperty("airline").GetProperty("name").GetString() ?? "",
                    DepartureAirport = item.GetProperty("departure").GetProperty("airport").GetString() ?? "",
                    DepartureTime = DateTime.Parse(item.GetProperty("departure").GetProperty("scheduled").GetString() ?? DateTime.MinValue.ToString()),
                    ArrivalAirport = item.GetProperty("arrival").GetProperty("airport").GetString() ?? "",
                    ArrivalTime = DateTime.Parse(item.GetProperty("arrival").GetProperty("scheduled").GetString() ?? DateTime.MinValue.ToString()),
                    Status = item.GetProperty("flight_status").GetString() ?? ""
                });
            }

            return results;
        }
    }
}


/*using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Travel.Application.Contracts.External;

namespace Travel.Infrastructure.External
{
    public class AviationStackService : IFlightService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public AviationStackService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Flights:ApiKey"] ?? throw new ArgumentNullException("Flights API key not configured");
        }

        public async Task<IEnumerable<FlightResult>> GetFlightsByDepartureAsync(string iataCode)
        {
            try
            {
                var response = await _httpClient.GetAsync($"flights?access_key={_apiKey}&dep_iata={iataCode}");
                if (!response.IsSuccessStatusCode)
                {
                    switch (response.StatusCode)
                    {
                        case System.Net.HttpStatusCode.Unauthorized:
                            throw new Exception("Invalid API key for flight data.");
                        case System.Net.HttpStatusCode.TooManyRequests:
                            throw new Exception("Rate limit exceeded for flight data API.");
                        default:
                            throw new Exception($"Error fetching flight data: {response.ReasonPhrase}");
                    }
                }

                var json = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("data", out var data))
                {
                    return new List<FlightResult>();
                }

                var results = new List<FlightResult>();
                foreach (var item in data.EnumerateArray())
                {
                    try
                    {
                        results.Add(new FlightResult
                        {
                            FlightNumber = item.GetProperty("flight").GetProperty("number").GetString() ?? "",
                            Airline = item.GetProperty("airline").GetProperty("name").GetString() ?? "",
                            DepartureAirport = item.GetProperty("departure").GetProperty("airport").GetString() ?? "",
                            DepartureTime = DateTime.Parse(item.GetProperty("departure").GetProperty("scheduled").GetString() ?? DateTime.MinValue.ToString()),
                            ArrivalAirport = item.GetProperty("arrival").GetProperty("airport").GetString() ?? "",
                            ArrivalTime = DateTime.Parse(item.GetProperty("arrival").GetProperty("scheduled").GetString() ?? DateTime.MinValue.ToString()),
                            Status = item.GetProperty("flight_status").GetString() ?? ""
                        });
                    }
                    catch (Exception ex)
                    {
                        // Logger.Warn("Vol ignoré à cause d'une erreur de parsing : " + ex.Message);
                        continue; // on ignore ce vol et continue
                    }
                }
                return results;
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Error connecting to flight data service: " + ex.Message);
            }
            catch (JsonException ex)
            {
                throw new Exception("Error parsing flight data response: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Unexpected error: " + ex.Message);
            }
        }
    }
}
*/