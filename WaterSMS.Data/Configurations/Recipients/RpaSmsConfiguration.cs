using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Recipients;

public class RpaSmsConfiguration : IEntityTypeConfiguration<RpaSms>
{
    public void Configure(EntityTypeBuilder<RpaSms> builder)
    {
        builder.ToTable("rpa_sms");

        builder.HasKey(x => x.SmsId);

        builder.Property(x => x.SmsId)
            .HasColumnName("sms_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RpaNumber)
            .HasColumnName("rpa_number");

        builder.Property(x => x.PhoneNumber)
            .HasColumnName("phone_number")
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.AttemptNumber)
            .HasColumnName("attempt_number")
            .HasDefaultValue(1);

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(30)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.AttemptedAt)
            .HasColumnName("attempted_at");

        builder.Property(x => x.ErrorMessage)
            .HasColumnName("error_message")
            .HasColumnType("varchar(max)");

        builder.HasOne(x => x.Rpa)
            .WithMany(x => x.RpaSms)
            .HasForeignKey(x => x.RpaNumber)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.RpaNumber,
            x.PhoneNumber,
            x.AttemptNumber
        }).IsUnique()
          .HasDatabaseName("UQ_rpa_sms_attempt");
    }
}
