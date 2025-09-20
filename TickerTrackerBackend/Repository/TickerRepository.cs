using TickerTrackerBackend.Models;
using TickerTrackerBackend.Repository.IRepositories;

namespace TickerTrackerBackend.Repository
{
    public class TickerRepository : ITickerRepository
    {
        public Task<Ticker> GetTickerAsync(string symbol, string market)
        {
            var dummyTicker = new Ticker
            {
                Symbol = symbol,
                Market = market
            };
            return Task.FromResult(dummyTicker);
        }
    }
}
