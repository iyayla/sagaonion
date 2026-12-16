using FluentValidation;
using FluentValidation.AspNetCore;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using SagaOnion.Order.Api.Endpoints.Orders;
using SagaOnion.Order.Application;
using SagaOnion.Order.Application.Contracts.Repositories;
using SagaOnion.Order.Persistence;
using SagaOnion.Order.Persistence.Consumers;
using SagaOnion.Order.Persistence.Repositories;
using SagaOnion.Shared;
using SagaOnion.Shared.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddMediatR(x => x.RegisterServicesFromAssemblyContaining(typeof(OrderApplicationAssembly)));
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining(typeof(OrderApplicationAssembly));

var busOptions = builder.Configuration.GetSection(nameof(BusOption)).Get<BusOption>()!;

builder.Services.AddMassTransit(configure =>
{
    configure.AddConsumer<OrderRequestCompletedEventConsumer>();
    configure.AddConsumer<OrderRequestFailedEventConsumer>();


    configure.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host(new Uri($"rabbitmq://{busOptions.Address}:{busOptions.Port}"), host =>
        {
            host.Username(busOptions.UserName);
            host.Password(busOptions.Password);
        });

        cfg.ReceiveEndpoint(RabbitMQSettingsConst.OrderRequestCompletedEventtQueueName, e =>
        {
            e.ConfigureConsumer<OrderRequestCompletedEventConsumer>(ctx);
        });

        cfg.ReceiveEndpoint(RabbitMQSettingsConst.OrderRequestFailedEventtQueueName, e =>
        {
            e.ConfigureConsumer<OrderRequestFailedEventConsumer>(ctx);
        });

        cfg.ConfigureEndpoints(ctx);
    });
});

builder.Services.AddDbContext<AppDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.AddOrderGroupEndpointExt();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}

app.Run();
