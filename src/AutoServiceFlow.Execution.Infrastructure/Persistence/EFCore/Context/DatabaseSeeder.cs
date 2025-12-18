using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.Interfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.ExecutionInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.TechnicianInterfaces;
using AutoServiceFlow.Execution.Domain.Interfaces.WorkstationInterfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var queueService = scope.ServiceProvider.GetRequiredService<IExecutionQueueService>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        try
        {
            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrated successfully");

            if (await context.Technicians.AnyAsync())
            {
                logger.LogInformation("Database already seeded");
                return;
            }

            var technicians = new[]
            {
                Technician.Create("Carlos Silva", "Motor e Câmbio"),
                Technician.Create("Roberto Santos", "Elétrica Automotiva"),
                Technician.Create("Fernando Lima", "Suspensão e Freios"),
                Technician.Create("Lucas Oliveira", "Ar Condicionado"),
            };

            var workstations = new[]
            {
                Workstation.Create("Box 01", "Elevador hidráulico principal"),
                Workstation.Create("Box 02", "Elevador secundário"),
                Workstation.Create("Box 03", "Área de diagnóstico eletrônico"),
                Workstation.Create("Box 04", "Alinhamento e balanceamento"),
            };

            await context.Technicians.AddRangeAsync(technicians);
            await context.Workstations.AddRangeAsync(workstations);

            var executions = new[]
            {
                ServiceExecution.Create(
                    Guid.NewGuid(), "OS-20251215-001",
                    Guid.NewGuid(), "João Silva",
                    Guid.NewGuid(), "Toyota Corolla 2022 - ABC-1234",
                    Guid.NewGuid(), "ORC-20251215-001", 2),
                ServiceExecution.Create(
                    Guid.NewGuid(), "OS-20251215-002",
                    Guid.NewGuid(), "Maria Santos",
                    Guid.NewGuid(), "Honda Civic 2021 - XYZ-5678",
                    Guid.NewGuid(), "ORC-20251215-002", 1),
                ServiceExecution.Create(
                    Guid.NewGuid(), "OS-20251215-003",
                    Guid.NewGuid(), "Carlos Oliveira",
                    Guid.NewGuid(), "Volkswagen Golf 2023 - DEF-9012",
                    Guid.NewGuid(), "ORC-20251215-003", 3),
            };

            await context.Executions.AddRangeAsync(executions);
            await context.SaveChangesAsync();

            foreach (var execution in executions)
            {
                await queueService.EnqueueAsync(execution.Id, execution.Priority);
            }

            logger.LogInformation("Database seeded with {TechnicianCount} technicians, {WorkstationCount} workstations, {ExecutionCount} executions",
                technicians.Length, workstations.Length, executions.Length);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }
}

