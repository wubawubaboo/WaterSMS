using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.WorkflowRuntime;

public class RpaApprovalConfiguration
    : IEntityTypeConfiguration<RpaApproval>
{
    public void Configure(EntityTypeBuilder<RpaApproval> builder)
    {
        builder.ToTable("rpa_approvals");

        builder.HasKey(x => x.RpaApprovalId);

        builder.Property(x => x.RpaApprovalId)
            .HasColumnName("rpa_approval_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RpaWorkflowInstanceId)
            .HasColumnName("rpa_workflow_instance_id");

        builder.Property(x => x.WorkflowStepId)
            .HasColumnName("workflow_step_id");

        builder.Property(x => x.ApproverUserId)
            .HasColumnName("approver_user_id");

        builder.Property(x => x.DepartmentId)
            .HasColumnName("department_id");

        builder.Property(x => x.ContentVersion)
            .HasColumnName("content_version");

        builder.Property(x => x.ApprovalStatus)
            .HasColumnName("approval_status")
            .HasMaxLength(20)
            .IsUnicode(false)
            .HasDefaultValue("Approved")
            .IsRequired();

        builder.Property(x => x.Remarks)
            .HasColumnName("remarks")
            .HasColumnType("varchar(max)");

        builder.Property(x => x.ApprovedAt)
            .HasColumnName("approved_at")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne<RpaWorkflowInstance>()
            .WithMany()
            .HasForeignKey(x => x.RpaWorkflowInstanceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<WorkflowStep>()
            .WithMany()
            .HasForeignKey(x => x.WorkflowStepId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.ApproverUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Department>()
            .WithMany()
            .HasForeignKey(x => x.DepartmentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.RpaWorkflowInstanceId,
            x.WorkflowStepId
        }).HasDatabaseName("IX_rpa_approvals_instance_step");

        builder.HasIndex(x => new
        {
            x.RpaWorkflowInstanceId,
            x.WorkflowStepId,
            x.ApproverUserId,
            x.ContentVersion
        }).IsUnique()
          .HasDatabaseName("UX_rpa_approvals_unique_version");
    }
}