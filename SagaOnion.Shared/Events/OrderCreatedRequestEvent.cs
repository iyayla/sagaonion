using SagaOnion.Shared.Messages;

namespace SagaOnion.Shared.Events;

public record OrderCreatedRequestEvent(Guid OrderId, List<OrderItemMessage> OrderItems, PaymentMessage Payment);