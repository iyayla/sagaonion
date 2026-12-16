using Microsoft.EntityFrameworkCore;

namespace SagaOnion.Stock.Api.Repositories;

public static class SeedData
{
    public static async Task AddSeedDataExt(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await dbContext.Stocks.AnyAsync())
            return;

        var stocks = new List<Stock>
        {
            new Stock { Id = Guid.CreateVersion7(), ProductId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Count = 100 },
            new Stock { Id = Guid.CreateVersion7(), ProductId = Guid.Parse("22222222-2222-2222-2222-222222222222"), Count = 100 },
            new Stock { Id = Guid.CreateVersion7(), ProductId = Guid.Parse("33333333-3333-3333-3333-333333333333"), Count = 100 }
        };

        await dbContext.Stocks.AddRangeAsync(stocks);
        await dbContext.SaveChangesAsync();
    }
}
