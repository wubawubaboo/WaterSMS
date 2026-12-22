using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Workflow;

public class WorkflowStepActionConfiguration
    : IEntityTypeConfiguration<WorkflowStepAction>
{
    public void Configure(EntityTypeBuilder<WorkflowStepAction> builder)
    {
        builder.ToTable("workflow_step_actions");

        builder.HasKey(x => x.WorkflowStepActionId);

        builder.Property(x => x.WorkflowStepActionId)
            .HasColumnName("workflow_step_action_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.WorkflowStepId)
            .HasColumnName("workflow_step_id");

        builder.Property(x => x.ActionCode)
            .HasColumnName("action_code")
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ActionName)
            .HasColumnName("action_name")
            .HasMaxLength(150)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.RequiresRemarks)
            .HasColumnName("requires_remarks")
            .HasDefaultValue(false);

        builder.Property(x => x.IsEnabled)
            .HasColumnName("is_enabled")
            .HasDefaultValue(true);

        builder.HasOne(x => x.Step)
            .WithMany(x => x.Actions)
            .HasForeignKey(x => x.WorkflowStepId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.WorkflowStepId,
            x.ActionCode
        }).IsUnique()
          .HasDatabaseName("UQ_workflow_step_actions_code");
    }
}