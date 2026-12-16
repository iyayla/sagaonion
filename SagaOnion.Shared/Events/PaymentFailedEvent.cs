using MassTransit;
using SagaOnion.Shared.Messages;

namespace SagaOnion.Shared.Events;


public class PaymentFailedEvent(Guid correlationId) : CorrelatedBy<Guid>
{
    public Guid CorrelationId { get; } = correlationId;

    public string Reason { get; set; } = string.Empty;
    public List<OrderItemMessage> OrderItems { get; set; } = [];
}
