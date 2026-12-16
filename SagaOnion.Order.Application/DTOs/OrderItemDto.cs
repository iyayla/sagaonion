namespace SagaOnion.Order.Application.DTOs;

public record OrderItemDto(Guid ProductId, int Count, decimal Price);
