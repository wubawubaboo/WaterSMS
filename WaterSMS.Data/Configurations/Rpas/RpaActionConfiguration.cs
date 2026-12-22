using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Rpas;

public class RpaActionConfiguration
    : IEntityTypeConfiguration<RpaAction>
{
    public void Configure(EntityTypeBuilder<RpaAction> builder)
    {
        builder.ToTable("rpa_actions");

        builder.HasKey(x => x.RpaActionId);

        builder.Property(x => x.RpaActionId)
            .HasColumnName("rpa_action_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RpaNumber)
            .HasColumnName("rpa_number");

        builder.Property(x => x.Action)
            .HasColumnName("rpa_action")
            .HasMaxLength(100)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.UserId)
            .HasColumnName("user_id");

        builder.Property(x => x.DateDone)
            .HasColumnName("date_done")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(x => x.Rpa)
            .WithMany(x => x.RpaActions)
            .HasForeignKey(x => x.RpaNumber)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany(x => x.RpaActions)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.RpaNumber,
            x.DateDone
        }).HasDatabaseName("IX_rpa_actions_rpa_date");

        builder.HasIndex(x => new
        {
            x.UserId,
            x.DateDone
        }).HasDatabaseName("IX_rpa_actions_user_date");
    }
}