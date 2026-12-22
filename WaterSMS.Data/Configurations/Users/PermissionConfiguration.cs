using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Users;

public class PermissionConfiguration
    : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions");

        builder.HasKey(x => x.PermissionId);

        builder.Property(x => x.PermissionId)
            .HasColumnName("permission_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.PermissionName)
            .HasColumnName("permission_name")
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.PermissionDescription)
            .HasColumnName("permission_description")
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(x => x.PermissionName)
            .IsUnique()
            .HasDatabaseName("UQ_permissions_name");
    }
}