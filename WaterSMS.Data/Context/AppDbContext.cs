using Microsoft.EntityFrameworkCore;
using WaterSMS.Models.Entities;
using WaterSMS.Business.DTOs.StoredProcedures;
namespace WaterSMS.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<PermissionMap> PermissionMaps => Set<PermissionMap>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DepartmentHead> DepartmentHeads => Set<DepartmentHead>();

    public DbSet<Rpa> Rpas => Set<Rpa>();
    public DbSet<RpaAction> RpaActions => Set<RpaAction>();
    public DbSet<Recipient> Recipients => Set<Recipient>();
    public DbSet<RpaSms> RpaSms => Set<RpaSms>();

    public DbSet<ZoneMbr> ZoneMbrs => Set<ZoneMbr>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<RpaStatusCountDto> RpaStatusCounts=> Set<RpaStatusCountDto>();
    public DbSet<MonthlyRpaStatsDto> MonthlyRpaStats=> Set<MonthlyRpaStatsDto>();
    public DbSet<RecentRpaDto> RecentRpas=> Set<RecentRpaDto>();
    public DbSet<PendingRpaDto> PendingRpas=> Set<PendingRpaDto>();
    public DbSet<RpaByDateRangeDto> RpaDateReports=> Set<RpaByDateRangeDto>();
    public DbSet<RpaByDepartmentDto> RpaDepartmentReports=> Set<RpaByDepartmentDto>();
    public DbSet<RpaActionHistoryDto> RpaActionHistories=> Set<RpaActionHistoryDto>();
    public DbSet<SmsDeliveryStatusDto> SmsDeliveryReports=> Set<SmsDeliveryStatusDto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // USERS
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId)
                .HasColumnName("user_id")
                .UseIdentityColumn();
            entity.Property(e => e.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(500);
                
            entity.Property(e => e.Fullname)
                .HasColumnName("fullname")
                .HasColumnType("varchar(150)")
                .IsRequired();

            entity.Property(e => e.Username)
                .HasColumnName("username")
                .HasColumnType("varchar(50)")
                .IsRequired();

            entity.Property(e => e.Position)
                .HasColumnName("position")
                .HasColumnType("varchar(100)")
                .IsRequired();

            entity.Property(e => e.DepartmentId)
                .HasColumnName("department_id");

            entity.HasIndex(e => e.Username)
                .IsUnique();

            entity.HasOne(e => e.Department)
                .WithMany(e => e.Users)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasColumnType("bit")
                .IsRequired();
        });

        // PERMISSIONS
        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("permissions");

            entity.HasKey(e => e.PermissionId);

            entity.Property(e => e.PermissionId)
                .HasColumnName("permission_id")
                .UseIdentityColumn();

            entity.Property(e => e.PermissionName)
                .HasColumnName("permission_name")
                .HasColumnType("varchar(50)")
                .IsRequired();

            entity.Property(e => e.PermissionDescription)
                .HasColumnName("permission_description")
                .HasColumnType("varchar(255)")
                .IsRequired();

            entity.HasIndex(e => e.PermissionName)
                .IsUnique();
        });

        // PERMISSION MAP
        modelBuilder.Entity<PermissionMap>(entity =>
        {
            entity.ToTable("permissionMap");

            entity.HasKey(e => new
            {
                e.UserId,
                e.PermissionId
            });

            entity.Property(e => e.UserId)
                .HasColumnName("user_id");

            entity.Property(e => e.PermissionId)
                .HasColumnName("permission_id");

            entity.HasOne(e => e.User)
                .WithMany(e => e.PermissionMaps)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Permission)
                .WithMany(e => e.PermissionMaps)
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // DEPARTMENTS
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("departments");

            entity.HasKey(e => e.DepartmentId);

            entity.Property(e => e.DepartmentId)
                .HasColumnName("department_id");

            entity.Property(e => e.DepartmentName)
                .HasColumnName("department_name")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(e => e.DepartmentName)
                .IsUnique();
        });

        // DEPARTMENT HEADS
        modelBuilder.Entity<DepartmentHead>(entity =>
        {
            entity.ToTable("department_heads");

            entity.HasKey(e => new
            {
                e.UserId,
                e.DepartmentId
            });

            entity.Property(e => e.UserId)
                .HasColumnName("user_id");

            entity.Property(e => e.DepartmentId)
                .HasColumnName("department_id");

            entity.HasIndex(e => e.DepartmentId)
                .IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(e => e.DepartmentHeads)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Department)
                .WithMany(e => e.DepartmentHeads)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ZONE MEMBERS
        modelBuilder.Entity<ZoneMbr>(entity =>
        {
            entity.ToTable("zone_mbrs");

            entity.HasKey(e => e.ZoneMbrId);

            entity.Property(e => e.ZoneMbrId)
                .HasColumnName("zone_mbr_id");

            entity.Property(e => e.ZoneMbrNumber)
                .HasColumnName("zone_mbr");

            entity.Property(e => e.Zone)
                .HasColumnName("zone");

            entity.Property(e => e.Mdr)
                .HasColumnName("mdr");

            entity.Property(e => e.Barangay)
                .HasColumnName("barangay")
                .HasMaxLength(100);

            entity.HasIndex(e => new
            {
                e.ZoneMbrNumber,
                e.Zone,
                e.Mdr
            }).IsUnique();
        });

        // ACCOUNTS
        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("accounts");

            entity.HasKey(e => e.AccountId);

            entity.Property(e => e.AccountId)
                .HasColumnName("account_id");

            entity.Property(e => e.AccountName)
                .HasColumnName("account_name")
                .HasMaxLength(150);

            entity.Property(e => e.Address)
                .HasColumnName("address")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.ZoneMbrId)
                .HasColumnName("zone_mbr_id");

            entity.HasIndex(e => e.ZoneMbrId);

            entity.HasOne(e => e.ZoneMbr)
                .WithMany(e => e.Accounts)
                .HasForeignKey(e => e.ZoneMbrId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RPAS
        modelBuilder.Entity<Rpa>(entity =>
        {
            entity.ToTable("rpas");

            entity.HasKey(e => e.RpaNumber);

            entity.Property(e => e.RpaNumber)
                .HasColumnName("rpa_number");

            entity.Property(e => e.Subject)
                .HasColumnName("subject")
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.ActivityDateTime)
                .HasColumnName("activity_date_time")
                .HasColumnType("datetime2");

            entity.Property(e => e.Message)
                .HasColumnName("message")
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasMaxLength(30)
                .HasDefaultValue("Pending");

            entity.Property(e => e.Remarks)
                .HasColumnName("remarks")
                .HasColumnType("nvarchar(max)");

            entity.Property(e => e.ConductorId)
                .HasColumnName("conductor_id");

            entity.Property(e => e.DateTimeReceived)
                .HasColumnName("date_time_received")
                .HasColumnType("datetime2");

            entity.Property(e => e.DateTimePosted)
                .HasColumnName("date_time_posted")
                .HasColumnType("datetime2");

            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ActivityDateTime);
            entity.HasIndex(e => e.ConductorId);

            entity.HasOne(e => e.Conductor)
                .WithMany(e => e.ConductedRpas)
                .HasForeignKey(e => e.ConductorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RPA ACTIONS
        modelBuilder.Entity<RpaAction>(entity =>
        {
            entity.ToTable("rpa_actions");

            entity.HasKey(e => e.RpaActionId);

            entity.Property(e => e.RpaActionId)
                .HasColumnName("rpa_action");

            entity.Property(e => e.RpaNumber)
                .HasColumnName("rpa_number");

            entity.Property(e => e.Action)
                .HasColumnName("action")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.UserId)
                .HasColumnName("user_id");

            entity.Property(e => e.DateDone)
                .HasColumnName("date_done")
                .HasColumnType("datetime2");

            entity.HasIndex(e => new
            {
                e.RpaNumber,
                e.DateDone
            });

            entity.HasIndex(e => new
            {
                e.UserId,
                e.DateDone
            });

            entity.HasOne(e => e.Rpa)
                .WithMany(e => e.RpaActions)
                .HasForeignKey(e => e.RpaNumber)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.User)
                .WithMany(e => e.RpaActions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RECIPIENTS
        modelBuilder.Entity<Recipient>(entity =>
        {
            entity.ToTable("recipients");

            entity.HasKey(e => e.RecipientId);

            entity.Property(e => e.RecipientId)
                .HasColumnName("recipient_id");

            entity.Property(e => e.RpaNumber)
                .HasColumnName("rpa_number");

            entity.Property(e => e.ZoneMbrId)
                .HasColumnName("zone_mbr_id");

            entity.Property(e => e.AccountId)
                .HasColumnName("account_id");

            entity.HasIndex(e => new
            {
                e.RpaNumber,
                e.ZoneMbrId
            })
            .IsUnique()
            .HasFilter("[zone_mbr_id] IS NOT NULL");

            entity.HasIndex(e => new
            {
                e.RpaNumber,
                e.AccountId
            })
            .IsUnique()
            .HasFilter("[account_id] IS NOT NULL");

            entity.HasOne(e => e.Rpa)
                .WithMany(e => e.Recipients)
                .HasForeignKey(e => e.RpaNumber)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ZoneMbr)
                .WithMany(e => e.Recipients)
                .HasForeignKey(e => e.ZoneMbrId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Account)
                .WithMany(e => e.Recipients)
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // RPA SMS
        modelBuilder.Entity<RpaSms>(entity =>
        {
            entity.ToTable("rpa_sms");

            entity.HasKey(e => e.SmsId);

            entity.Property(e => e.SmsId)
                .HasColumnName("sms_id");

            entity.Property(e => e.RpaNumber)
                .HasColumnName("rpa_number");

            entity.Property(e => e.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.AttemptNumber)
                .HasColumnName("attempt_number")
                .HasDefaultValue(1);

            entity.Property(e => e.Status)
                .HasColumnName("status")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(e => e.AttemptedAt)
                .HasColumnName("attempted_at")
                .HasColumnType("datetime2");

            entity.Property(e => e.ErrorMessage)
                .HasColumnName("error_message")
                .HasColumnType("nvarchar(max)");

            entity.HasIndex(e => new
            {
                e.RpaNumber,
                e.PhoneNumber,
                e.AttemptNumber
            }).IsUnique();

            entity.HasOne(e => e.Rpa)
                .WithMany(e => e.RpaSms)
                .HasForeignKey(e => e.RpaNumber)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RpaStatusCountDto>().HasNoKey();
        modelBuilder.Entity<MonthlyRpaStatsDto>().HasNoKey();
        modelBuilder.Entity<RecentRpaDto>().HasNoKey();
        modelBuilder.Entity<PendingRpaDto>().HasNoKey();
        modelBuilder.Entity<RpaByDateRangeDto>().HasNoKey();
        modelBuilder.Entity<RpaByDepartmentDto>().HasNoKey();
        modelBuilder.Entity<RpaActionHistoryDto>().HasNoKey();
        modelBuilder.Entity<SmsDeliveryStatusDto>().HasNoKey();
    }
}