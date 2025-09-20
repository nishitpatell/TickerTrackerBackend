using TickerTrackerBackend.Models;
using TickerTrackerBackend.Repository.IRepositories;
using TickerTrackerBackend.Service.IServices;

namespace TickerTrackerBackend.Service
{
    public class TickerService : ITickerService
    {
        private readonly ITickerRepository _tickerRepository;

        public TickerService(ITickerRepository tickerRepository)
        {
            _tickerRepository = tickerRepository;
        }
        public Task<Ticker> GetTickerAsync(string symbol, string market)
        {
            return _tickerRepository.GetTickerAsync(symbol, market);
        }
    }
}
