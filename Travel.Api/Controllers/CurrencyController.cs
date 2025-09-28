using Microsoft.AspNetCore.Mvc;
using Travel.Application.Contracts.External;

namespace Travel.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class CurrencyController : ControllerBase
    {
        private readonly ICurrencyService _currencyService;

        public CurrencyController(ICurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        [HttpGet("convert")]
        public async Task<IActionResult> Convert(string from, string to, decimal amount)
        {
            try
            {
                var result = await _currencyService.ConvertAsync(from, to, amount);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(503, new { error = ex.Message });
            }
        }
    }
}
