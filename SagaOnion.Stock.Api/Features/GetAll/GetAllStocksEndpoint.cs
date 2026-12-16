using MediatR;
using Microsoft.EntityFrameworkCore;
using SagaOnion.Shared.Models;
using SagaOnion.Stock.Api.Repositories;

namespace SagaOnion.Stock.Api.Features.GetAll;

public record GetAllStocksQuery : IRequest<ApiResponse<List<Repositories.Stock>>>;

public class GetAllStocksQueryHandler(AppDbContext context)
    : IRequestHandler<GetAllStocksQuery, ApiResponse<List<Repositories.Stock>>>
{
    public async Task<ApiResponse<List<Repositories.Stock>>> Handle(GetAllStocksQuery request,
        CancellationToken cancellationToken)
    {
        var stocks = await context.Stocks.ToListAsync(cancellationToken);
        return ApiResponse<List<Repositories.Stock>>.SuccessResult(stocks);
    }
}

public static class GetAllStocksEndpoint
{
    public static RouteGroupBuilder GetAllStockGroupItemEndpoint(this RouteGroupBuilder group)
    {
        group.MapGet("/",
                async (IMediator mediator) =>
                {
                    var result = await mediator.Send(new GetAllStocksQuery());
                    return Results.Ok(result);
                }
            );

        return group;
    }
}
