using MassTransit;
using Microsoft.Extensions.Logging;
using SagaOnion.Order.Domain.Enums;
using SagaOnion.Shared.Events;

namespace SagaOnion.Order.Persistence.Consumers;

//todo: Move to new infrastructure project
public class OrderRequestCompletedEventConsumer(AppDbContext dbContext, ILogger<OrderRequestCompletedEventConsumer> logger) : IConsumer<OrderRequestCompletedEvent>
{
    public async Task Consume(ConsumeContext<OrderRequestCompletedEvent> context)
    {
        var order = await dbContext.Orders.FindAsync(context.Message.OrderId);

        if (order != null)
        {
            order.OrderStatus = OrderStatuses.Complete;
            await dbContext.SaveChangesAsync();

            logger.LogInformation($"Order (Id={context.Message.OrderId}) status changed : {order.OrderStatus}");
        }
        else
        {
            logger.LogError($"Order (Id={context.Message.OrderId}) not found");
        }
    }
}
