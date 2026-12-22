using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Workflow;

public class WorkflowTemplateConfiguration
    : IEntityTypeConfiguration<WorkflowTemplate>
{
    public void Configure(EntityTypeBuilder<WorkflowTemplate> builder)
    {
        builder.ToTable("workflow_templates");

        builder.HasKey(x => x.WorkflowTemplateId);

        builder.Property(x => x.WorkflowTemplateId)
            .HasColumnName("workflow_template_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.TemplateCode)
            .HasColumnName("template_code")
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.TemplateName)
            .HasColumnName("template_name")
            .HasMaxLength(200)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(1000)
            .IsUnicode(false);

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedByUserId)
            .HasColumnName("created_by_user_id");

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(x => x.CreatedByUser)
            .WithMany(x => x.CreatedWorkflowTemplates)
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.TemplateCode)
            .IsUnique()
            .HasDatabaseName("UQ_workflow_templates_code");
    }
}