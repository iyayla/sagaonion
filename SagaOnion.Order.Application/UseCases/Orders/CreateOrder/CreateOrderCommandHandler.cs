using MassTransit;
using MediatR;
using SagaOnion.Order.Application.Contracts.Repositories;
using SagaOnion.Shared;
using SagaOnion.Shared.Events;
using SagaOnion.Shared.Messages;
using SagaOnion.Shared.Models;

namespace SagaOnion.Order.Application.UseCases.Orders.CreateOrder;

internal class CreateOrderCommandHandler(IGenericRepository<Domain.Entities.Order> orderRepository, ISendEndpointProvider sendEndpointProvider) : IRequestHandler<CreateOrderCommand, ApiResponse<Guid>>
{
    public async Task<ApiResponse<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var entity = new Domain.Entities.Order
        {
            Id = Guid.CreateVersion7(),
            OrderStatus = Domain.Enums.OrderStatuses.Suspend,
            Address = new Domain.Entities.Address
            {
                Line = request.Address.Line,
                Province = request.Address.Province,
                District = request.Address.District
            },
            OrderItems = request.OrderItems.Select(x => new Domain.Entities.OrderItem
            {
                Id = Guid.CreateVersion7(),
                ProductId = x.ProductId,
                Count = x.Count,
                Price = x.Price
            }).ToList()
        };

        await orderRepository.UpsertAsync(entity: entity, id: null);

        var sendEndpoint = await sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMQSettingsConst.OrderSaga}"));

        var ordersList = entity.OrderItems.Select(x => new OrderItemMessage(x.ProductId, x.Count)).ToList();

        var orderCreatedRequestEvent = new OrderCreatedRequestEvent(entity.Id, ordersList, new PaymentMessage(request.Payment.CardName, request.Payment.CardNumber, request.Payment.Expiration, request.Payment.CVV, entity.OrderItems.Sum(x => x.Price * x.Count)));

        await sendEndpoint.Send(orderCreatedRequestEvent, cancellationToken);

        return ApiResponse<Guid>.SuccessResult(entity.Id);
    }
}
