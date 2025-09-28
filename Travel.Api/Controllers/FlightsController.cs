using Microsoft.AspNetCore.Mvc;
using Travel.Application.Contracts.External;

namespace Travel.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class FlightsController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightsController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet("departures/{iataCode}")]
        public async Task<IActionResult> GetDepartures(string iataCode)
        {
            var flights = await _flightService.GetFlightsByDepartureAsync(iataCode);
            return Ok(flights);
        }
    }
}

/*using Microsoft.AspNetCore.Mvc;
using Travel.Application.Contracts.External;

namespace Travel.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class FlightsController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightsController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet("departures/{iataCode}")]
        public async Task<IActionResult> GetDepartures(string iataCode)
        {
            try
            {
                var flights = await _flightService.GetFlightsByDepartureAsync(iataCode);
                return Ok(flights);
            }
            catch (Exception ex)
            {
                return StatusCode(503, new { error = ex.Message });
            }
        }
    }
}
*/