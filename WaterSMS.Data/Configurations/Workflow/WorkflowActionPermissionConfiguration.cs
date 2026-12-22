using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Workflow;

public class WorkflowActionPermissionConfiguration
    : IEntityTypeConfiguration<WorkflowActionPermission>
{
    public void Configure(EntityTypeBuilder<WorkflowActionPermission> builder)
    {
        builder.ToTable("workflow_action_permissions");

        builder.HasKey(x => x.WorkflowActionPermissionId);

        builder.Property(x => x.WorkflowActionPermissionId)
            .HasColumnName("workflow_action_permission_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.WorkflowStepActionId)
            .HasColumnName("workflow_step_action_id");

        builder.Property(x => x.PermissionId)
            .HasColumnName("permission_id");

        builder.HasOne(x => x.WorkflowStepAction)
            .WithMany(x => x.Permissions)
            .HasForeignKey(x => x.WorkflowStepActionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Permission)
            .WithMany(x => x.WorkflowActionPermissions)
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.WorkflowStepActionId,
            x.PermissionId
        }).IsUnique().HasDatabaseName("UQ_workflow_action_permissions");
    }
}