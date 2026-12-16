using MassTransit;
using Microsoft.EntityFrameworkCore;
using SagaOnion.SagaWorker.StateMachine;
using SagaOnion.SagaWorker.StateMachine.Repositories;
using SagaOnion.Shared;
using SagaOnion.Shared.Options;
using System.Reflection;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

var busOptions = builder.Configuration.GetSection(nameof(BusOption)).Get<BusOption>()!;

builder.Services.AddMassTransit(cfg =>
{

    cfg.AddSagaStateMachine<OrderStateMachine, OrderStateInstance>().EntityFrameworkRepository(opt =>
    {
        opt.AddDbContext<DbContext, OrderStateDbContext>((provider, builderr) =>
        {
            builderr.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"), m =>
            {
                m.MigrationsAssembly(Assembly.GetExecutingAssembly().GetName().Name);
            });
        });
    });

    cfg.UsingRabbitMq((provider, configure) =>
    {
        configure.Host(new Uri($"rabbitmq://{busOptions.Address}:{busOptions.Port}"), host =>
        {
            host.Username(busOptions.UserName);
            host.Password(busOptions.Password);
        });

        configure.UseMessageRetry(x => x.Immediate(4));

        configure.ReceiveEndpoint(RabbitMQSettingsConst.OrderSaga, e =>
        {
            e.ConfigureSaga<OrderStateInstance>(provider);
        });
    });
});



var host = builder.Build();


host.Run();
