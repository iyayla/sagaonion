using MediatR;
using SagaOnion.Order.Application.DTOs;
using SagaOnion.Shared.Models;

namespace SagaOnion.Order.Application.UseCases.Orders.CreateOrder;

public record CreateOrderCommand(List<OrderItemDto> OrderItems, PaymentDto Payment, AddressDto Address) : IRequest<ApiResponse<Guid>>;
