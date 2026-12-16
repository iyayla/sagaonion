using MediatR;
using SagaOnion.Order.Application.Contracts.Repositories;
using SagaOnion.Order.Application.DTOs;
using SagaOnion.Shared.Models;

namespace SagaOnion.Order.Application.UseCases.Orders.GetOrders;

public class GetOrdersQueryHandler(IGenericRepository<Domain.Entities.Order> orderRepository) : IRequestHandler<GetOrdersQuery, ApiResponse<List<GetOrdersResponse>>>
{
    public async Task<ApiResponse<List<GetOrdersResponse>>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var items = await orderRepository.FindAllWithIncludeList(
            x => true,
            x => x.OrderItems
            );
        
        var responses = items.Select(item => new GetOrdersResponse(item.DateCreated, item.OrderItems.Select(oi => new OrderItemDto(oi.ProductId, oi.Count, oi.Price)).ToList())).ToList();

        return ApiResponse<List<GetOrdersResponse>>.SuccessResult(responses);
    }
}
