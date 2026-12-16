using MassTransit;
using Microsoft.EntityFrameworkCore;
using SagaOnion.Shared.Events;
using SagaOnion.Stock.Api.Repositories;

namespace SagaOnion.Stock.Api.Consumers;

public class OrderCreatedEventConsumer(AppDbContext dbContext, ILogger<OrderCreatedEventConsumer> logger, IPublishEndpoint publishEndpoint) : IConsumer<OrderCreatedEvent>
{
    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var stockResult = new List<bool>();

        foreach (var item in context.Message.OrderItems)
        {
            stockResult.Add(
                await dbContext.Stocks.AnyAsync(x => x.ProductId == item.ProductId && x.Count >= item.Count));
        }

        if (stockResult.All(x => x.Equals(true)))
        {
            foreach (var item in context.Message.OrderItems)
            {
                var stock = await dbContext.Stocks.FirstOrDefaultAsync(x => x.ProductId == item.ProductId);

                if (stock != null)
                {
                    stock.Count -= item.Count;
                }

                await dbContext.SaveChangesAsync();
            }

            logger.LogInformation($"Stock was reserved for CorrelationId Id :{context.Message.CorrelationId}");

            StockReservedEvent stockReservedEvent = new StockReservedEvent(context.Message.CorrelationId)
            {
                OrderItems = context.Message.OrderItems
            };

            await publishEndpoint.Publish(stockReservedEvent);
        }
        else
        {
            await publishEndpoint.Publish(new StockNotReservedEvent(context.Message.CorrelationId)
            {
                Reason = "Not enough stock"
            });

            logger.LogInformation($"Not enough stock for CorrelationId Id :{context.Message.CorrelationId}");
        }

    }
}
