using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Workflow;

public class WorkflowStepConfiguration
    : IEntityTypeConfiguration<WorkflowStep>
{
    public void Configure(EntityTypeBuilder<WorkflowStep> builder)
    {
        builder.ToTable("workflow_steps");

        builder.HasKey(x => x.WorkflowStepId);

        builder.Property(x => x.WorkflowStepId)
            .HasColumnName("workflow_step_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.WorkflowTemplateId)
            .HasColumnName("workflow_template_id");

        builder.Property(x => x.StepCode)
            .HasColumnName("step_code")
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.StepName)
            .HasColumnName("step_name")
            .HasMaxLength(200)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.StepDescription)
            .HasColumnName("step_description")
            .HasMaxLength(1000)
            .IsUnicode(false);

        builder.Property(x => x.SequenceNumber)
            .HasColumnName("sequence_number");

        builder.Property(x => x.ScopeResolution)
            .HasColumnName("scope_resolution")
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.PermissionMatchMode)
            .HasColumnName("permission_match_mode")
            .HasMaxLength(10)
            .IsUnicode(false)
            .HasDefaultValue("ANY")
            .IsRequired();

        builder.Property(x => x.CompletionPolicy)
            .HasColumnName("completion_policy")
            .HasMaxLength(20)
            .IsUnicode(false)
            .HasDefaultValue("First")
            .IsRequired();

        builder.Property(x => x.IsInitialStep)
            .HasColumnName("is_initial_step")
            .HasDefaultValue(false);

        builder.Property(x => x.IsTerminalStep)
            .HasColumnName("is_terminal_step")
            .HasDefaultValue(false);

        builder.Property(x => x.IsEnabled)
            .HasColumnName("is_enabled")
            .HasDefaultValue(true);

        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false);

        builder.HasOne(x => x.WorkflowTemplate)
            .WithMany(x => x.Steps)
            .HasForeignKey(x => x.WorkflowTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.WorkflowTemplateId,
            x.StepCode
        }).IsUnique()
          .HasFilter("[is_deleted] = 0")
          .HasDatabaseName("UQ_workflow_steps_code");

        builder.HasIndex(x => new
        {
            x.WorkflowTemplateId,
            x.SequenceNumber
        }).IsUnique()
          .HasFilter("[is_deleted] = 0")
          .HasDatabaseName("UQ_workflow_steps_sequence");

        builder.HasIndex(x => x.WorkflowTemplateId)
            .IsUnique()
            .HasFilter("[is_initial_step] = 1 AND [is_deleted] = 0")
            .HasDatabaseName("UX_workflow_steps_one_initial");
    }
}