namespace SagaOnion.Shared.Messages;

public record OrderItemMessage(Guid ProductId, int Count);
