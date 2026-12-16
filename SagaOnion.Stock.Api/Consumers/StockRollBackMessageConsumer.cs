using MassTransit;
using Microsoft.EntityFrameworkCore;
using SagaOnion.Shared.Messages;
using SagaOnion.Stock.Api.Repositories;

namespace SagaOnion.Stock.Api.Consumers;

public class StockRollBackMessageConsumer(AppDbContext dbContext, ILogger<StockRollBackMessageConsumer> logger) : IConsumer<StockRollbackMessage>
{
    public async Task Consume(ConsumeContext<StockRollbackMessage> context)
    {
        foreach (var item in context.Message.OrderItems)
        {
            var stock = await dbContext.Stocks.FirstOrDefaultAsync(x => x.ProductId == item.ProductId);

            if (stock != null)
            {
                stock.Count += item.Count;
                await dbContext.SaveChangesAsync();
            }
        }

        logger.LogInformation($"Stock was released");
    }
}
