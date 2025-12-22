using AutoServiceFlow.Execution.Api.Configurations;
using AutoServiceFlow.Execution.Api.ExceptionHandlers;
using AutoServiceFlow.Execution.Api.Services;
using AutoServiceFlow.Execution.Application;
using AutoServiceFlow.Execution.Infrastructure;
using AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging("execution-service");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenTelemetryObservability(builder.Configuration, "execution-service");
builder.Services.AddRateLimiting();
builder.Services.AddSecurityServices();
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var healthChecks = builder.Services.AddHealthChecks();
var pgConnString = builder.Configuration.GetConnectionString("DefaultConnection");
var redisConnString = builder.Configuration["Redis:ConnectionString"];
if (!string.IsNullOrEmpty(pgConnString)) healthChecks.AddNpgSql(pgConnString);
if (!string.IsNullOrEmpty(redisConnString)) healthChecks.AddRedis(redisConnString);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Execution Service API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    await DatabaseSeeder.SeedAsync(app.Services);
}

app.UseExceptionHandler();
app.UseSerilogRequestLogging();
app.UseSecurityMiddlewares(app.Environment);
app.UseJwtAuthentication();
app.UseRateLimiter();

app.MapApiEndpoints();
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
