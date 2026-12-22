using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Workflow;

public class WorkflowRoutingRuleConfiguration
    : IEntityTypeConfiguration<WorkflowRoutingRule>
{
    public void Configure(EntityTypeBuilder<WorkflowRoutingRule> builder)
    {
        builder.ToTable("workflow_routing_rules");

        builder.HasKey(x => x.WorkflowRoutingRuleId);

        builder.Property(x => x.WorkflowRoutingRuleId)
            .HasColumnName("workflow_routing_rule_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.WorkflowStepId)
            .HasColumnName("workflow_step_id");

        builder.Property(x => x.RoutingType)
            .HasColumnName("routing_type")
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ConfiguredDepartmentId)
            .HasColumnName("configured_department_id");

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true);

        builder.HasOne(x => x.WorkflowStep)
            .WithMany(x => x.RoutingRules)
            .HasForeignKey(x => x.WorkflowStepId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ConfiguredDepartment)
            .WithMany(x => x.WorkflowRoutingRules)
            .HasForeignKey(x => x.ConfiguredDepartmentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.WorkflowStepId)
            .IsUnique()
            .HasDatabaseName("UX_workflow_routing_rules_step");
    }
}