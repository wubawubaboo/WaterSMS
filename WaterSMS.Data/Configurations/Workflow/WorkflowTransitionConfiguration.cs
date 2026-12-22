using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Workflow;

public class WorkflowTransitionConfiguration
    : IEntityTypeConfiguration<WorkflowTransition>
{
    public void Configure(EntityTypeBuilder<WorkflowTransition> builder)
    {
        builder.ToTable("workflow_transitions");

        builder.HasKey(x => x.WorkflowTransitionId);

        builder.Property(x => x.WorkflowTransitionId)
            .HasColumnName("workflow_transition_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.WorkflowTemplateVersionId)
            .HasColumnName("workflow_template_version_id");

        builder.Property(x => x.FromStepId)
            .HasColumnName("from_step_id");

        builder.Property(x => x.ToStepId)
            .HasColumnName("to_step_id");

        builder.Property(x => x.TransitionCode)
            .HasColumnName("transition_code")
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.TransitionName)
            .HasColumnName("transition_name")
            .HasMaxLength(150)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.TransitionType)
            .HasColumnName("transition_type")
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.RequiresRemarks)
            .HasColumnName("requires_remarks")
            .HasDefaultValue(false);

        builder.HasOne(x => x.WorkflowTemplateVersion)
            .WithMany(x => x.Transitions)
            .HasForeignKey(x => x.WorkflowTemplateVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.FromStep)
            .WithMany(x => x.OutgoingTransitions)
            .HasForeignKey(x => x.FromStepId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ToStep)
            .WithMany(x => x.IncomingTransitions)
            .HasForeignKey(x => x.ToStepId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.WorkflowTemplateVersionId,
            x.TransitionCode
        }).IsUnique()
          .HasDatabaseName("UQ_workflow_transitions_code");
    }
}