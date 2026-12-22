using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Users;

public class DepartmentConfiguration
    : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");

        builder.HasKey(x => x.DepartmentId);

        builder.Property(x => x.DepartmentId)
            .HasColumnName("department_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.DepartmentName)
            .HasColumnName("department_name")
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.HasMany(x => x.Users)
            .WithOne(x => x.Department)
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}