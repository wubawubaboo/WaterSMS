using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.WorkflowRuntime;

public class RpaWorkflowHistoryConfiguration
    : IEntityTypeConfiguration<RpaWorkflowHistory>
{
    public void Configure(EntityTypeBuilder<RpaWorkflowHistory> builder)
    {
        builder.ToTable("rpa_workflow_history");

        builder.HasKey(x => x.RpaWorkflowHistoryId);

        builder.Property(x => x.RpaWorkflowHistoryId)
            .HasColumnName("rpa_workflow_history_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RpaWorkflowInstanceId)
            .HasColumnName("rpa_workflow_instance_id");

        builder.Property(x => x.FromStepId)
            .HasColumnName("from_step_id");

        builder.Property(x => x.ToStepId)
            .HasColumnName("to_step_id");

        builder.Property(x => x.ActionCode)
            .HasColumnName("action_code")
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ActorUserId)
            .HasColumnName("actor_user_id");

        builder.Property(x => x.Remarks)
            .HasColumnName("remarks")
            .HasColumnType("varchar(max)");

        builder.Property(x => x.ContentVersion)
            .HasColumnName("content_version");

        builder.Property(x => x.PerformedAt)
            .HasColumnName("performed_at")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(x => x.Instance)
            .WithMany(x => x.History)
            .HasForeignKey(x => x.RpaWorkflowInstanceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.FromStep)
            .WithMany()
            .HasForeignKey(x => x.FromStepId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ToStep)
            .WithMany()
            .HasForeignKey(x => x.ToStepId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Actor)
            .WithMany(x => x.WorkflowHistoryActions)
            .HasForeignKey(x => x.ActorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.RpaWorkflowInstanceId,
            x.PerformedAt
        }).HasDatabaseName("IX_rpa_workflow_history_instance_date");
    }
}