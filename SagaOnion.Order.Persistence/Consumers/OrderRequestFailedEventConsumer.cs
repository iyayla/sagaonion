using MassTransit;
using Microsoft.Extensions.Logging;
using SagaOnion.Order.Domain.Enums;
using SagaOnion.Shared.Events;

namespace SagaOnion.Order.Persistence.Consumers;

//todo: Move to new infrastructure project
public class OrderRequestFailedEventConsumer(AppDbContext dbContext, ILogger<OrderRequestFailedEventConsumer> logger) : IConsumer<OrderRequestFailedEvent>
{
    public async Task Consume(ConsumeContext<OrderRequestFailedEvent> context)
    {
        var order = await dbContext.Orders.FindAsync(context.Message.OrderId);

        if (order != null)
        {
            order.OrderStatus = OrderStatuses.Fail;
            order.FailMessage = context.Message.Reason;
            await dbContext.SaveChangesAsync();

            logger.LogInformation($"Order (Id={context.Message.OrderId}) status changed : {order.OrderStatus}");
        }
        else
        {
            logger.LogError($"Order (Id={context.Message.OrderId}) not found");
        }
    }
}
