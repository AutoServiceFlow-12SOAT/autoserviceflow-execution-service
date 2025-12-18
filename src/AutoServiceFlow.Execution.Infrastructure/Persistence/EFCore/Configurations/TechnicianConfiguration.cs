using AutoServiceFlow.Execution.Domain.Entities.TechnicianEntities;
using AutoServiceFlow.Execution.Domain.ValueObjects.Executions;
using AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;
using AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Configurations;

public class TechnicianConfiguration : IEntityTypeConfiguration<Technician>
{
    public void Configure(EntityTypeBuilder<Technician> builder)
    {
        builder.ToTable("technicians");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");

        builder.Property(t => t.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired()
            .HasConversion(
                v => v.Value,
                v => TechnicianName.Create(v));

        builder.Property(t => t.Specialization).HasColumnName("specialization").HasMaxLength(100);
        builder.Property(t => t.Status).HasColumnName("status").IsRequired();
        builder.Property(t => t.CurrentExecutionId).HasColumnName("current_execution_id");
        builder.Property(t => t.CurrentWorkstationId).HasColumnName("current_workstation_id");
        builder.Property(t => t.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(t => t.LastActivityAt).HasColumnName("last_activity_at");
        builder.Property(t => t.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.IsActive);
    }
}

