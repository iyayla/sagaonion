using MediatR;
using SagaOnion.Order.Application.DTOs;
using SagaOnion.Shared.Models;

namespace SagaOnion.Order.Application.UseCases.Orders.GetOrders;

public record GetOrdersQuery : IRequest<ApiResponse<List<GetOrdersResponse>>>;