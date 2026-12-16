namespace SagaOnion.Order.Application.DTOs;

public record GetOrdersResponse(DateTime Created, List<OrderItemDto> Items);
