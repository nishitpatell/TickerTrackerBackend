using TickerTrackerBackend.Models;

namespace TickerTrackerBackend.Service.IServices
{
    public interface ITickerService
    {
        Task<Ticker> GetTickerAsync(string symbol, string market);
    }
}
