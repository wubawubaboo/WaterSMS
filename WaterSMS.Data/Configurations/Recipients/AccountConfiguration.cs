using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Recipients;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");

        builder.HasKey(x => x.AccountId);

        builder.Property(x => x.AccountId)
            .HasColumnName("account_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.AccountName)
            .HasColumnName("account_name")
            .HasMaxLength(150)
            .IsUnicode(false);

        builder.Property(x => x.Address)
            .HasColumnName("address")
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.ZoneMbrId)
            .HasColumnName("zone_mbr_id");

        builder.HasOne(x => x.ZoneMbr)
            .WithMany(x => x.Accounts)
            .HasForeignKey(x => x.ZoneMbrId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ZoneMbrId)
            .HasDatabaseName("IX_accounts_zone_mbr_id");
    }
}
