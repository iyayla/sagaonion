using MediatR;
using Microsoft.AspNetCore.Mvc;
using SagaOnion.Order.Application.UseCases.Orders.CreateOrder;
using SagaOnion.Shared.Filters;
using SagaOnion.Shared.Models;

namespace SagaOnion.Order.Api.Endpoints.Orders;

public static class CreateOrderEndpoint
{
    public static RouteGroupBuilder CreateOrderGroupItemEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/",
                async ([FromBody] CreateOrderCommand command, [FromServices] IMediator mediator) =>
                {
                    var result = await mediator.Send(command);
                    return Results.Ok(result);
                }
                )
            .WithName("CreateOrder")
            .Produces<ApiResponse<Guid>>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError)
            .AddEndpointFilter<ValidationFilter<CreateOrderCommand>>();

        return group;
    }
}