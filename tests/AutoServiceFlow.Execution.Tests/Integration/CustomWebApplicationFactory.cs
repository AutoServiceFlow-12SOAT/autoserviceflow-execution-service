using System.Security.Claims;
using System.Text.Encodings.Web;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Persistence;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.ExecutionRepositories;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.TechnicianRepositories;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Repositories.WorkstationRepositories;
using MassTransit;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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

            var massTransitDescriptors = services
                .Where(d => 
                    d.ServiceType.FullName?.Contains("MassTransit") == true ||
                    d.ImplementationType?.FullName?.Contains("MassTransit") == true ||
                    d.ServiceType == typeof(IBus) ||
                    d.ServiceType == typeof(IBusControl) ||
                    d.ServiceType == typeof(IPublishEndpoint) ||
                    d.ServiceType == typeof(ISendEndpointProvider) ||
                    (d.ServiceType == typeof(Microsoft.Extensions.Hosting.IHostedService) &&
                     d.ImplementationType?.FullName?.Contains("MassTransit") == true))
                .ToList();
            
            foreach (var descriptor in massTransitDescriptors)
            {
                services.Remove(descriptor);
            }

            var publishEndpointMock = Substitute.For<IPublishEndpoint>();
            services.AddSingleton(publishEndpointMock);

            services.AddAuthentication("Test")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
            
            services.PostConfigure<AuthenticationOptions>(options =>
            {
                options.DefaultAuthenticateScheme = "Test";
                options.DefaultChallengeScheme = "Test";
            });
        });
    }
}

public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, "TestUser"),
            new Claim(ClaimTypes.Email, "test@test.com"),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(ClaimTypes.Role, "Technician"),
            new Claim(ClaimTypes.Role, "User")
        };
        
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "Test");

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
