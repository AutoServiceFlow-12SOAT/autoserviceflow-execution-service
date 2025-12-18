using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Messaging.Consumers;
using AutoServiceFlow.Execution.Infrastructure.Persistence;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.ExecutionRepositories;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.TechnicianRepositories;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.WorkstationRepositories;
using AutoServiceFlow.Execution.Infrastructure.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace AutoServiceFlow.Execution.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgreSQL");

        if (!string.IsNullOrEmpty(connectionString) && connectionString != "InMemoryDatabase")
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));
        }

        var redisConnectionString = configuration.GetConnectionString("Redis");
        
        if (!string.IsNullOrEmpty(redisConnectionString) && redisConnectionString != "InMemoryDatabase")
        {
            services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString));
        }

        services.AddScoped<IExecutionRepository, ExecutionRepository>();
        services.AddScoped<ITechnicianRepository, TechnicianRepository>();
        services.AddScoped<IWorkstationRepository, WorkstationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IExecutionQueueService, RedisExecutionQueueService>();

        services.AddMessaging(configuration);

        return services;
    }

    private static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqHost = configuration["RabbitMQ:Host"] ?? "localhost";
        var rabbitMqUser = configuration["RabbitMQ:Username"] ?? "guest";
        var rabbitMqPass = configuration["RabbitMQ:Password"] ?? "guest";

        services.AddMassTransit(x =>
        {
            x.AddConsumer<BudgetApprovedConsumer>();
            x.AddConsumer<OrderCancelledConsumer>();
            x.AddConsumer<PaymentConfirmedConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqHost, "/", h =>
                {
                    h.Username(rabbitMqUser);
                    h.Password(rabbitMqPass);
                });

                cfg.ReceiveEndpoint("execution-budget-approved", e =>
                {
                    e.ConfigureConsumer<BudgetApprovedConsumer>(context);
                });

                cfg.ReceiveEndpoint("execution-order-cancelled", e =>
                {
                    e.ConfigureConsumer<OrderCancelledConsumer>(context);
                });

                cfg.ReceiveEndpoint("execution-payment-confirmed", e =>
                {
                    e.ConfigureConsumer<PaymentConfirmedConsumer>(context);
                });
            });
        });

        return services;
    }
}
