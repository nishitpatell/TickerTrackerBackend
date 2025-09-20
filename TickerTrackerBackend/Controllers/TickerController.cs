using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TickerTrackerBackend.Models;
using TickerTrackerBackend.Service.IServices;

namespace TickerTrackerBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TickerController : ControllerBase
    {
        private readonly ITickerService _tickerService;

        // Dependency Injection of service interface promotes loose coupling (Dependency Inversion).
        public TickerController(ITickerService tickerService)
        {
            _tickerService = tickerService;
        }

        // HTTP GET endpoint /api/ticker/{symbol}/{market}
        [HttpGet("{symbol}/{market}")]
        public async Task<ActionResult<Ticker>> GetTicker(string symbol, string market)
        {
            var ticker = await _tickerService.GetTickerAsync(symbol, market);
            if (ticker == null)
            {
                return NotFound();
            }
            return Ok(ticker);
        }
    }
}
