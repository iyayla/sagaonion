using MassTransit;
using SagaOnion.Shared.Events;

namespace SagaOnion.Payment.Api.Consumers;

public class StockReservedRequestPaymentConsumer(ILogger<StockReservedRequestPaymentConsumer> logger, IPublishEndpoint publishEndpoint) : IConsumer<StockReservedRequestPayment>
{

    public async Task Consume(ConsumeContext<StockReservedRequestPayment> context)
    {
        var balance = 3000m;

        if (balance > context.Message.payment.TotalPrice)
        {
            logger.LogInformation($"{context.Message.payment.TotalPrice} TL was withdrawn from credit card");

            await publishEndpoint.Publish(new PaymentCompletedEvent(context.Message.CorrelationId));
        }
        else
        {
            logger.LogInformation($"{context.Message.payment.TotalPrice} TL was not withdrawn from credit card");

            await publishEndpoint.Publish(new PaymentFailedEvent(context.Message.CorrelationId) { Reason = "not enough balance", OrderItems = context.Message.OrderItems });
        }
    }
}
