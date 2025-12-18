using AutoServiceFlow.Execution.Domain.Entities.WorkstationEntities;
using AutoServiceFlow.Execution.Domain.ValueObjects.Executions;
using AutoServiceFlow.Execution.Domain.ValueObjects.Technicians;
using AutoServiceFlow.Execution.Domain.ValueObjects.Workstations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoServiceFlow.Execution.Infrastructure.Persistence.EFCore.Configurations;

public class WorkstationConfiguration : IEntityTypeConfiguration<Workstation>
{
    public void Configure(EntityTypeBuilder<Workstation> builder)
    {
        builder.ToTable("workstations");

        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).HasColumnName("id");

        builder.Property(w => w.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired()
            .HasConversion(
                v => v.Value,
                v => WorkstationName.Create(v));

        builder.HasIndex(w => w.Name).IsUnique();

        builder.Property(w => w.Description).HasColumnName("description").HasMaxLength(200);
        builder.Property(w => w.Status).HasColumnName("status").IsRequired();
        builder.Property(w => w.CurrentExecutionId).HasColumnName("current_execution_id");
        builder.Property(w => w.CurrentTechnicianId).HasColumnName("current_technician_id");
        builder.Property(w => w.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(w => w.IsActive).HasColumnName("is_active").IsRequired();

        builder.HasIndex(w => w.Status);
        builder.HasIndex(w => w.IsActive);
    }
}

