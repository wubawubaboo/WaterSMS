namespace WaterSMS.Models.Entities;

public class Permission
{
    public int PermissionId { get; set; }
    public string PermissionName { get; set; } = string.Empty;
    public string PermissionDescription { get; set; } = string.Empty;

    public ICollection<PermissionAssignment> Assignments { get; set; }
        = new List<PermissionAssignment>();

    public ICollection<WorkflowStepPermission> WorkflowStepPermissions { get; set; }
        = new List<WorkflowStepPermission>();

    public ICollection<WorkflowActionPermission> WorkflowActionPermissions { get; set; }
        = new List<WorkflowActionPermission>();
}