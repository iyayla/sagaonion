using MassTransit;
using Microsoft.EntityFrameworkCore;
using SagaOnion.Shared;
using SagaOnion.Shared.Options;
using SagaOnion.Stock.Api;
using SagaOnion.Stock.Api.Consumers;
using SagaOnion.Stock.Api.Features;
using SagaOnion.Stock.Api.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddMediatR(x => x.RegisterServicesFromAssemblyContaining(typeof(StockApiAssembly)));

var busOptions = builder.Configuration.GetSection(nameof(BusOption)).Get<BusOption>()!;

builder.Services.AddMassTransit(configure =>
{
    configure.AddConsumer<OrderCreatedEventConsumer>();

    configure.AddConsumer<StockRollBackMessageConsumer>();


    configure.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(new Uri($"rabbitmq://{busOptions.Address}:{busOptions.Port}"), host =>
        {
            host.Username(busOptions.UserName);
            host.Password(busOptions.Password);
        });

        cfg.ReceiveEndpoint(RabbitMQSettingsConst.StockOrderCreatedEventQueueName, e =>
        {
            e.ConfigureConsumer<OrderCreatedEventConsumer>(ctx);
        });

        cfg.ReceiveEndpoint(RabbitMQSettingsConst.StockRollBackMessageQueueName, e =>
        {
            e.ConfigureConsumer<StockRollBackMessageConsumer>(ctx);
        });

        cfg.ConfigureEndpoints(ctx);
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("StockDb");
});


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.AddSeedDataExt().ContinueWith(x =>
{
    Console.WriteLine(x.IsFaulted ? x.Exception?.Message : "Seed data has been saved successfully");
});

app.AddStockGroupEndpointExt();

app.Run();
