using Microsoft.EntityFrameworkCore;
using TickerTrackerBackend.Models;

namespace TickerTrackerBackend.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSet representing tickers table in Supabase PostgreSQL
        public DbSet<Ticker> Tickers { get; set; }
    }
}
