using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Persistence;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.ExecutionRepositories;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.TechnicianRepositories;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.WorkstationRepositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using StackExchange.Redis;

namespace AutoServiceFlow.Execution.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"TestDb_{Guid.NewGuid()}";
    
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(_dbName);
                options.ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });

            services.RemoveAll<IConnectionMultiplexer>();
            var mockRedis = Substitute.For<IConnectionMultiplexer>();
            var mockDb = Substitute.For<IDatabase>();
            mockRedis.GetDatabase(Arg.Any<int>(), Arg.Any<object>()).Returns(mockDb);
            services.AddSingleton(mockRedis);

            services.RemoveAll<IExecutionQueueService>();
            var mockQueueService = Substitute.For<IExecutionQueueService>();
            services.AddSingleton(mockQueueService);

            services.RemoveAll<IUnitOfWork>();
            services.RemoveAll<IExecutionRepository>();
            services.RemoveAll<ITechnicianRepository>();
            services.RemoveAll<IWorkstationRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IExecutionRepository, ExecutionRepository>();
            services.AddScoped<ITechnicianRepository, TechnicianRepository>();
            services.AddScoped<IWorkstationRepository, WorkstationRepository>();
        });
    }
}

