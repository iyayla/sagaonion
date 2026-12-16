using MassTransit;
using SagaOnion.Shared.Messages;

namespace SagaOnion.Shared.Events;


public class StockReservedEvent(Guid correlationId) : CorrelatedBy<Guid>
{
    public Guid CorrelationId { get; } = correlationId;

    public List<OrderItemMessage> OrderItems { get; set; } = [];
}