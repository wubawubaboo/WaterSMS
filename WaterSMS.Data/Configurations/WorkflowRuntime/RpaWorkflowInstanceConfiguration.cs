using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.WorkflowRuntime;

public class RpaWorkflowInstanceConfiguration
    : IEntityTypeConfiguration<RpaWorkflowInstance>
{
    public void Configure(EntityTypeBuilder<RpaWorkflowInstance> builder)
    {
        builder.ToTable("rpa_workflow_instances");

        builder.HasKey(x => x.RpaWorkflowInstanceId);

        builder.Property(x => x.RpaWorkflowInstanceId)
            .HasColumnName("rpa_workflow_instance_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RpaNumber)
            .HasColumnName("rpa_number");

        builder.Property(x => x.WorkflowTemplateVersionId)
            .HasColumnName("workflow_template_version_id");

        builder.Property(x => x.CurrentStepId)
            .HasColumnName("current_step_id");

        builder.Property(x => x.WorkflowStatus)
            .HasColumnName("workflow_status")
            .HasMaxLength(20)
            .IsUnicode(false)
            .HasDefaultValue("InProgress")
            .IsRequired();

        builder.Property(x => x.StartedAt)
            .HasColumnName("started_at")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(x => x.CompletedAt)
            .HasColumnName("completed_at");

        builder.Property(x => x.RowVersion)
            .HasColumnName("row_version")
            .IsRowVersion();

        builder.HasOne(x => x.Rpa)
            .WithOne(x => x.WorkflowInstance)
            .HasForeignKey<RpaWorkflowInstance>(x => x.RpaNumber)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TemplateVersion)
            .WithMany(x => x.Instances)
            .HasForeignKey(x => x.WorkflowTemplateVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CurrentStep)
            .WithMany()
            .HasForeignKey(x => x.CurrentStepId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.RpaNumber)
            .IsUnique()
            .HasDatabaseName("UQ_rpa_workflow_instances_rpa");

        builder.HasIndex(x => new
        {
            x.CurrentStepId,
            x.WorkflowStatus
        }).HasDatabaseName("IX_rpa_workflow_instances_current_step");
    }
}