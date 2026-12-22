using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Recipients;

public class RecipientConfiguration : IEntityTypeConfiguration<Recipient>
{
    public void Configure(EntityTypeBuilder<Recipient> builder)
    {
        builder.ToTable("recipients");

        builder.HasKey(x => x.RecipientId);

        builder.Property(x => x.RecipientId)
            .HasColumnName("recipient_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RpaNumber)
            .HasColumnName("rpa_number");

        builder.Property(x => x.ZoneMbrId)
            .HasColumnName("zone_mbr_id");

        builder.Property(x => x.AccountId)
            .HasColumnName("account_id");

        builder.HasOne(x => x.Rpa)
            .WithMany(x => x.Recipients)
            .HasForeignKey(x => x.RpaNumber)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ZoneMbr)
            .WithMany(x => x.Recipients)
            .HasForeignKey(x => x.ZoneMbrId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Account)
            .WithMany(x => x.Recipients)
            .HasForeignKey(x => x.AccountId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.RpaNumber,
            x.AccountId
        }).IsUnique()
          .HasFilter("[account_id] IS NOT NULL")
          .HasDatabaseName("UQ_recipients_rpa_account");

        builder.HasIndex(x => new
        {
            x.RpaNumber,
            x.ZoneMbrId
        }).IsUnique()
          .HasFilter("[zone_mbr_id] IS NOT NULL")
          .HasDatabaseName("UQ_recipients_rpa_zone");
    }
}
