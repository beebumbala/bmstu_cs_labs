using Lab10.stocks;
using Microsoft.EntityFrameworkCore;

namespace Lab10.data;

public class StocksContext : DbContext
{
    private string path;

    public DbSet<Ticker> Tickers => Set<Ticker>();
    public DbSet<Price> Prices => Set<Price>();
    public DbSet<TodaysCondition> TodaysCondition => Set<TodaysCondition>();

    public StocksContext(string path)
    {
        this.path = path;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={path}");

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Ticker>().HasIndex(item => item.Symbol).IsUnique();
        model.Entity<Price>().HasIndex(item => new { item.TickerId, item.Date }).IsUnique();
        model.Entity<TodaysCondition>().HasOne(item => item.Ticker)
            .WithOne(item => item.Condition).HasForeignKey<TodaysCondition>(item => item.TickerId);
    }
}
