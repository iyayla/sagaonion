using MassTransit;

namespace SagaOnion.Shared.Events;

public class StockNotReservedEvent(Guid correlationId) : CorrelatedBy<Guid>
{
    public Guid CorrelationId { get; } = correlationId;

    public string Reason { get; set; } = string.Empty;
}