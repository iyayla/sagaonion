using MediatR;
using Microsoft.AspNetCore.Mvc;
using SagaOnion.Order.Application.DTOs;
using SagaOnion.Order.Application.UseCases.Orders.GetOrders;
using SagaOnion.Shared.Models;

namespace SagaOnion.Order.Api.Endpoints.Orders;

public static class GetOrdersEndpoint
{
    public static RouteGroupBuilder GetOrdersGroupItemEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (IMediator mediator) =>
                (Results.Ok(await mediator.Send(new GetOrdersQuery()))))
            .WithName("GetOrders")
            .Produces<ApiResponse<List<GetOrdersResponse>>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);


        return group;
    }
}
