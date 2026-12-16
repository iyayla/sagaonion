using SagaOnion.Stock.Api.Features.GetAll;

namespace SagaOnion.Stock.Api.Features;

public static class StockEndpointExt
{
    public static void AddStockGroupEndpointExt(this WebApplication app)
    {
        app.MapGroup("api/stocks")
            .GetAllStockGroupItemEndpoint()
            ;
    }
}
