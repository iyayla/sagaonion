using MassTransit;
using SagaOnion.Payment.Api.Consumers;
using SagaOnion.Shared;
using SagaOnion.Shared.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var busOptions = builder.Configuration.GetSection(nameof(BusOption)).Get<BusOption>()!;

builder.Services.AddMassTransit(configure =>
{
    configure.AddConsumer<StockReservedRequestPaymentConsumer>();

    configure.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(new Uri($"rabbitmq://{busOptions.Address}:{busOptions.Port}"), host =>
        {
            host.Username(busOptions.UserName);
            host.Password(busOptions.Password);
        });

        cfg.ReceiveEndpoint(RabbitMQSettingsConst.PaymentStockReservedRequestQueueName, e =>
        {
            e.ConfigureConsumer<StockReservedRequestPaymentConsumer>(ctx);
        });

        cfg.ConfigureEndpoints(ctx);
    });
});


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
