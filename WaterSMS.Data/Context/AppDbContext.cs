using Microsoft.EntityFrameworkCore;
using WaterSMS.Business.DTOs.StoredProcedures;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Rpa> Rpas => Set<Rpa>();
    public DbSet<RpaAction> RpaActions => Set<RpaAction>();
    public DbSet<Recipient> Recipients => Set<Recipient>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<ZoneMbr> ZoneMbrs => Set<ZoneMbr>();
    public DbSet<RpaSms> RpaSms => Set<RpaSms>();
    public DbSet<PermissionAssignment> PermissionAssignments => Set<PermissionAssignment>();
    public DbSet<WorkflowTemplate> WorkflowTemplates => Set<WorkflowTemplate>();
    public DbSet<WorkflowTemplateVersion> WorkflowTemplateVersions => Set<WorkflowTemplateVersion>();
    public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();
    public DbSet<WorkflowStepPermission> WorkflowStepPermissions => Set<WorkflowStepPermission>();
    public DbSet<WorkflowStepAction> WorkflowStepActions => Set<WorkflowStepAction>();
    public DbSet<WorkflowActionPermission> WorkflowActionPermissions => Set<WorkflowActionPermission>();
    public DbSet<WorkflowTransition> WorkflowTransitions => Set<WorkflowTransition>();
    public DbSet<WorkflowRoutingRule> WorkflowRoutingRules => Set<WorkflowRoutingRule>();
    public DbSet<RpaWorkflowInstance> RpaWorkflowInstances => Set<RpaWorkflowInstance>();
    public DbSet<RpaWorkflowHistory> RpaWorkflowHistory => Set<RpaWorkflowHistory>();
    public DbSet<RpaApproval> RpaApprovals => Set<RpaApproval>();
    public DbSet<RpaStatusCountDto> RpaStatusCounts => Set<RpaStatusCountDto>();
    public DbSet<MonthlyRpaStatsDto> MonthlyRpaStats => Set<MonthlyRpaStatsDto>();
    public DbSet<RecentRpaDto> RecentRpas => Set<RecentRpaDto>();
    public DbSet<PendingRpaDto> PendingRpas => Set<PendingRpaDto>();
    public DbSet<RpaByDateRangeDto> RpaDateReports => Set<RpaByDateRangeDto>();
    public DbSet<RpaByDepartmentDto> RpaDepartmentReports => Set<RpaByDepartmentDto>();
    public DbSet<RpaActionHistoryDto> RpaActionHistories => Set<RpaActionHistoryDto>();
    public DbSet<SmsDeliveryStatusDto> SmsDeliveryReports => Set<SmsDeliveryStatusDto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<RpaStatusCountDto>().HasNoKey();
        modelBuilder.Entity<MonthlyRpaStatsDto>().HasNoKey();
        modelBuilder.Entity<RecentRpaDto>().HasNoKey();
        modelBuilder.Entity<PendingRpaDto>().HasNoKey();
        modelBuilder.Entity<RpaByDateRangeDto>().HasNoKey();
        modelBuilder.Entity<RpaByDepartmentDto>().HasNoKey();
        modelBuilder.Entity<RpaActionHistoryDto>().HasNoKey();
        modelBuilder.Entity<SmsDeliveryStatusDto>().HasNoKey();
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );
    }
}