namespace Travel.Application.Contracts.External
{
    public interface IFlightService
    {
        Task<IEnumerable<FlightResult>> GetFlightsByDepartureAsync(string iataCode);
    }

    public class FlightResult
    {
        public string FlightNumber { get; set; } = string.Empty;
        public string Airline { get; set; } = string.Empty;
        public string DepartureAirport { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public string ArrivalAirport { get; set; } = string.Empty;
        public DateTime ArrivalTime { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
