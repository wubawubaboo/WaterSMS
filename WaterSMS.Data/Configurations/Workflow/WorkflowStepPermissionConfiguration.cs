using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Workflow;

public class WorkflowStepPermissionConfiguration
    : IEntityTypeConfiguration<WorkflowStepPermission>
{
    public void Configure(EntityTypeBuilder<WorkflowStepPermission> builder)
    {
        builder.ToTable("workflow_step_permissions");

        builder.HasKey(x => x.WorkflowStepPermissionId);

        builder.Property(x => x.WorkflowStepPermissionId)
            .HasColumnName("workflow_step_permission_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.WorkflowStepId)
            .HasColumnName("workflow_step_id");

        builder.Property(x => x.PermissionId)
            .HasColumnName("permission_id");

        builder.HasOne(x => x.Step)
            .WithMany(x => x.Permissions)
            .HasForeignKey(x => x.WorkflowStepId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Permission)
            .WithMany(x => x.WorkflowStepPermissions)
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.WorkflowStepId,
            x.PermissionId
        }).IsUnique()
          .HasDatabaseName("UQ_workflow_step_permissions");
    }
}