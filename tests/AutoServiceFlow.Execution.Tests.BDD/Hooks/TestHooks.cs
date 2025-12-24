using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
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
using Reqnroll;
using StackExchange.Redis;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace AutoServiceFlow.Execution.Tests.BDD.Hooks;

[Binding]
public class TestHooks
{
    private static WebApplicationFactory<Program>? _factory;
    private static HttpClient? _client;

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        _factory = new BddWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [BeforeScenario]
    public void BeforeScenario(ScenarioContext scenarioContext)
    {
        // Reset authentication state before each scenario
        BddTestAuthHandler.IsAuthenticated = true;
        BddTestAuthHandler.CurrentRole = "Admin";
        BddTestAuthHandler.CurrentUserId = "test-user-id";

        scenarioContext["HttpClient"] = _client;
        scenarioContext["Factory"] = _factory;
    }
}

public class BddWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            var dbName = $"BddTestDb_{Guid.NewGuid()}";
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
                options.ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });

            // Mock Redis
            services.RemoveAll<IConnectionMultiplexer>();
            var mockRedis = Substitute.For<IConnectionMultiplexer>();
            var mockDb = Substitute.For<IDatabase>();
            mockRedis.GetDatabase(Arg.Any<int>(), Arg.Any<object>()).Returns(mockDb);
            services.AddSingleton(mockRedis);

            // Mock Queue Service
            services.RemoveAll<IExecutionQueueService>();
            services.AddSingleton(Substitute.For<IExecutionQueueService>());

            // Mock MassTransit
            services.RemoveAll<IPublishEndpoint>();
            services.AddSingleton(Substitute.For<IPublishEndpoint>());

            // Remove all authentication-related services
            var authDescriptors = services
                .Where(d => d.ServiceType.FullName?.Contains("Authentication") == true ||
                           d.ServiceType.FullName?.Contains("JwtBearer") == true)
                .ToList();
            foreach (var descriptor in authDescriptors)
            {
                services.Remove(descriptor);
            }

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "TestScheme";
                options.DefaultChallengeScheme = "TestScheme";
                options.DefaultScheme = "TestScheme";
            })
            .AddScheme<AuthenticationSchemeOptions, BddTestAuthHandler>("TestScheme", options => { });

            var authzDescriptors = services
                .Where(d => d.ServiceType.FullName?.Contains("Authorization") == true)
                .ToList();
            foreach (var descriptor in authzDescriptors)
            {
                services.Remove(descriptor);
            }

            services.AddAuthorization(options =>
            {
                options.AddPolicy("Authenticated", policy => policy.RequireAuthenticatedUser());
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("TechnicianOrAdmin", policy => policy.RequireRole("Technician", "Admin"));
            });
        });
    }
}

public class BddTestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public static string? CurrentRole { get; set; } = "Admin";
    public static string? CurrentUserId { get; set; } = "test-user-id";
    public static bool IsAuthenticated { get; set; } = true;

    public static void Reset()
    {
        IsAuthenticated = true;
        CurrentRole = "Admin";
        CurrentUserId = "test-user-id";
    }

    public BddTestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!IsAuthenticated)
        {
            return Task.FromResult(AuthenticateResult.Fail("Not authenticated"));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, CurrentUserId ?? "test-user"),
            new(ClaimTypes.Name, "Test User"),
            new(ClaimTypes.Email, "test@example.com"),
        };

        if (!string.IsNullOrEmpty(CurrentRole))
        {
            claims.Add(new Claim(ClaimTypes.Role, CurrentRole));
        }

        var identity = new ClaimsIdentity(claims, "TestScheme");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "TestScheme");

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

