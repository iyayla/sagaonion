using MassTransit;
using SagaOnion.Shared.Messages;

namespace SagaOnion.Shared.Events;


public class StockReservedRequestPayment(Guid correlationId) : CorrelatedBy<Guid>
{
    public Guid CorrelationId { get; } = correlationId;
    public PaymentMessage payment { get; set; } = default!;
    public List<OrderItemMessage> OrderItems { get; set; } = [];
}