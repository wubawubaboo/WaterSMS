using Microsoft.EntityFrameworkCore;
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly
        );
    }
}