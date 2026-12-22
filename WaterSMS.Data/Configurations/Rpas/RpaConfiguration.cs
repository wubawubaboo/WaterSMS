using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Rpas;

public class RpaConfiguration : IEntityTypeConfiguration<Rpa>
{
    public void Configure(EntityTypeBuilder<Rpa> builder)
    {
        builder.ToTable("rpas");

        builder.HasKey(x => x.RpaNumber);

        builder.Property(x => x.RpaNumber)
            .HasColumnName("rpa_number")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Subject)
            .HasColumnName("subject")
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ActivityDateTime)
            .HasColumnName("activity_date_time");

        builder.Property(x => x.Message)
            .HasColumnName("message")
            .HasColumnType("varchar(max)")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(30)
            .IsUnicode(false)
            .HasDefaultValue("Pending")
            .IsRequired();

        builder.Property(x => x.Remarks)
            .HasColumnName("remarks")
            .HasColumnType("varchar(max)");

        builder.Property(x => x.CreatedByUserId)
            .HasColumnName("created_by_user_id");

        builder.Property(x => x.OriginDepartmentId)
            .HasColumnName("origin_department_id");

        builder.Property(x => x.ContentVersion)
            .HasColumnName("content_version")
            .HasDefaultValue(1);

        builder.Property(x => x.ConductorId)
            .HasColumnName("conductor_id");

        builder.Property(x => x.DateTimeReceived)
            .HasColumnName("date_time_received");

        builder.Property(x => x.DateTimePosted)
            .HasColumnName("date_time_posted");

        builder.HasOne(x => x.CreatedByUser)
            .WithMany(x => x.CreatedRpas)
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.OriginDepartment)
            .WithMany(x => x.OriginatedRpas)
            .HasForeignKey(x => x.OriginDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Conductor)
            .WithMany(x => x.ConductedRpas)
            .HasForeignKey(x => x.ConductorId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CreatedByUserId)
            .HasDatabaseName("IX_rpas_created_by");

        builder.HasIndex(x => new
        {
            x.OriginDepartmentId,
            x.Status
        }).HasDatabaseName("IX_rpas_origin_department_status");

        builder.HasIndex(x => new
        {
            x.Status,
            x.ActivityDateTime,
            x.ConductorId
        }).HasDatabaseName("IX_rpas_status_activity_conductor");
    }
}