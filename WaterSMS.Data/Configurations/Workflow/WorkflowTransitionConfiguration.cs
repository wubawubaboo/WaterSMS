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

        builder.Property(x => x.TransitionType)
            .HasColumnName("transition_type")
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.RequiresRemarks)
            .HasColumnName("requires_remarks")
            .HasDefaultValue(false);

        builder.HasOne(x => x.WorkflowTemplateVersion)
            .WithMany()
            .HasForeignKey(x => x.WorkflowTemplateVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<WorkflowStep>()
            .WithMany()
            .HasForeignKey(x => x.FromStepId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<WorkflowStep>()
            .WithMany()
            .HasForeignKey(x => x.ToStepId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}