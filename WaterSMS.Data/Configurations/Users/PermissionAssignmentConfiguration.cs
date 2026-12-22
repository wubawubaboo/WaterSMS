using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Users;

public class PermissionAssignmentConfiguration
    : IEntityTypeConfiguration<PermissionAssignment>
{
    public void Configure(EntityTypeBuilder<PermissionAssignment> builder)
    {
        builder.ToTable("permission_assignments");

        builder.HasKey(x => x.PermissionAssignmentId);

        builder.Property(x => x.PermissionAssignmentId)
            .HasColumnName("permission_assignment_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.PermissionId)
            .HasColumnName("permission_id");

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.Property(x => x.ScopeType)
            .HasColumnName("scope_type")
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ScopeId)
            .HasColumnName("scope_id");

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true);

        builder.Property(x => x.EffectiveFrom)
            .HasColumnName("effective_from");

        builder.Property(x => x.EffectiveTo)
            .HasColumnName("effective_to");

        builder.Property(x => x.AssignedByUserId)
            .HasColumnName("assigned_by_user_id");

        builder.Property(x => x.AssignedAt)
            .HasColumnName("assigned_at")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(x => x.User)
            .WithMany(x => x.PermissionAssignments)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Permission)
            .WithMany(x => x.Assignments)
            .HasForeignKey(x => x.PermissionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Department)
            .WithMany(x => x.PermissionAssignments)
            .HasForeignKey(x => x.ScopeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AssignedByUser)
            .WithMany(x => x.PermissionAssignmentsGranted)
            .HasForeignKey(x => x.AssignedByUserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.UserId,
            x.PermissionId,
            x.ScopeType,
            x.ScopeId
        }).IsUnique()
          .HasDatabaseName("UX_permission_assignments_user_permission_scope");
    }
}