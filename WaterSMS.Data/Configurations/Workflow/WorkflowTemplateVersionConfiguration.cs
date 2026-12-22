using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Workflow;

public class WorkflowTemplateVersionConfiguration
    : IEntityTypeConfiguration<WorkflowTemplateVersion>
{
    public void Configure(EntityTypeBuilder<WorkflowTemplateVersion> builder)
    {
        builder.ToTable("workflow_template_versions");

        builder.HasKey(x => x.WorkflowTemplateVersionId);

        builder.Property(x => x.WorkflowTemplateVersionId)
            .HasColumnName("workflow_template_version_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.WorkflowTemplateId)
            .HasColumnName("workflow_template_id");

        builder.Property(x => x.VersionNumber)
            .HasColumnName("version_number");

        builder.Property(x => x.VersionStatus)
            .HasColumnName("version_status")
            .HasMaxLength(20)
            .IsUnicode(false)
            .HasDefaultValue("Draft")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(x => x.PublishedAt)
            .HasColumnName("published_at");

        builder.HasOne(x => x.WorkflowTemplate)
            .WithMany(x => x.Versions)
            .HasForeignKey(x => x.WorkflowTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.WorkflowTemplateId,
            x.VersionNumber
        }).IsUnique()
          .HasDatabaseName("UQ_workflow_template_versions_number");
    }
}