using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ServiceExecution> Executions { get; set; } = null!;
    public DbSet<Technician> Technicians { get; set; } = null!;
    public DbSet<Workstation> Workstations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new Configurations.ExecutionConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.TechnicianConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.WorkstationConfiguration());
    }
}

