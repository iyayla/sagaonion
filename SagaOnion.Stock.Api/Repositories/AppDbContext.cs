using Microsoft.EntityFrameworkCore;

namespace SagaOnion.Stock.Api.Repositories;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Stock> Stocks { get; set; }
}
