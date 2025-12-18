using AutoServiceFlow.Execution.Domain.Entities.ExecutionEntities;
using AutoServiceFlow.Execution.Domain.ValueObjects.Executions;
using AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;
using AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Configurations;

public class ExecutionConfiguration : IEntityTypeConfiguration<ServiceExecution>
{
    public void Configure(EntityTypeBuilder<ServiceExecution> builder)
    {
        builder.ToTable("executions");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        builder.Property(e => e.Code)
            .HasColumnName("code")
            .HasMaxLength(50)
            .IsRequired()
            .HasConversion(
                v => v.Value,
                v => ExecutionCode.Create(v));

        builder.HasIndex(e => e.Code).IsUnique();

        builder.Property(e => e.OrderId).HasColumnName("order_id").IsRequired();
        builder.Property(e => e.OrderCode).HasColumnName("order_code").HasMaxLength(50).IsRequired();
        builder.HasIndex(e => e.OrderId).IsUnique();

        builder.Property(e => e.ClientId).HasColumnName("client_id").IsRequired();
        builder.Property(e => e.ClientName).HasColumnName("client_name").HasMaxLength(100).IsRequired();

        builder.Property(e => e.VehicleId).HasColumnName("vehicle_id").IsRequired();
        builder.Property(e => e.VehicleDescription).HasColumnName("vehicle_description").HasMaxLength(200).IsRequired();

        builder.Property(e => e.BudgetId).HasColumnName("budget_id").IsRequired();
        builder.Property(e => e.BudgetCode).HasColumnName("budget_code").HasMaxLength(50).IsRequired();

        builder.Property(e => e.TechnicianId).HasColumnName("technician_id");
        builder.Property(e => e.TechnicianName).HasColumnName("technician_name").HasMaxLength(100);

        builder.Property(e => e.WorkstationId).HasColumnName("workstation_id");
        builder.Property(e => e.WorkstationName).HasColumnName("workstation_name").HasMaxLength(50);

        builder.Property(e => e.Status).HasColumnName("status").IsRequired();
        builder.Property(e => e.Priority).HasColumnName("priority").IsRequired();
        builder.Property(e => e.ProgressPercent).HasColumnName("progress_percent").IsRequired();

        builder.Property(e => e.DiagnosticNotes)
            .HasColumnName("diagnostic_notes")
            .HasMaxLength(2000)
            .HasConversion(
                v => v.Value,
                v => string.IsNullOrEmpty(v) ? DiagnosticNotes.Empty() : DiagnosticNotes.Create(v));

        builder.Property(e => e.RepairNotes).HasColumnName("repair_notes").HasMaxLength(2000);
        builder.Property(e => e.FailureReason).HasColumnName("failure_reason").HasMaxLength(500);

        builder.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(e => e.AssignedAt).HasColumnName("assigned_at");
        builder.Property(e => e.StartedAt).HasColumnName("started_at");
        builder.Property(e => e.CompletedAt).HasColumnName("completed_at");
        builder.Property(e => e.EstimatedCompletionAt).HasColumnName("estimated_completion_at");

        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.TechnicianId);
    }
}

