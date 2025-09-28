namespace Travel.Application.Contracts.External
{
    public interface IWeatherService
    {
        Task<WeatherResult> GetWeatherAsync(string city);
    }

    public class WeatherResult
    {
        public string City { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
