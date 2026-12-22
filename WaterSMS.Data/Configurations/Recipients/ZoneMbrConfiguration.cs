using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Configurations.Recipients;

public class ZoneMbrConfiguration : IEntityTypeConfiguration<ZoneMbr>
{
    public void Configure(EntityTypeBuilder<ZoneMbr> builder)
    {
        builder.ToTable("zone_mbrs");

        builder.HasKey(x => x.ZoneMbrId);

        builder.Property(x => x.ZoneMbrId)
            .HasColumnName("zone_mbr_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ZoneMbrNumber)
            .HasColumnName("zone_mbr");

        builder.Property(x => x.Zone)
            .HasColumnName("zone");

        builder.Property(x => x.Mdr)
            .HasColumnName("mdr");

        builder.Property(x => x.Barangay)
            .HasColumnName("barangay")
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.HasIndex(x => new
        {
            x.ZoneMbrNumber,
            x.Zone,
            x.Mdr
        }).IsUnique()
          .HasFilter("[zone_mbr] IS NOT NULL AND [zone] IS NOT NULL AND [mdr] IS NOT NULL")
          .HasDatabaseName("UQ_zone_mbrs_composite");
    }
}
