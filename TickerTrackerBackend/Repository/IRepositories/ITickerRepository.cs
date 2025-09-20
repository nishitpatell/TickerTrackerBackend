using TickerTrackerBackend.Models;

namespace TickerTrackerBackend.Repository.IRepositories
{
    public interface ITickerRepository
    {
        Task<Ticker> GetTickerAsync(string symbol, string market);
    }
}
