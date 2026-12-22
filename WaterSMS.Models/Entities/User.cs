namespace WaterSMS.Models.Entities;

public class User
{
    public int UserId { get; set; }
    public string Fullname { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string Position { get; set; } = string.Empty;
    public string? PasswordHash { get; set; }
    public bool IsActive { get; set; } = true;

    public Department Department { get; set; } = null!;

    public ICollection<PermissionAssignment> PermissionAssignments { get; set; }
        = new List<PermissionAssignment>();

    public ICollection<PermissionAssignment> PermissionAssignmentsGranted { get; set; }
        = new List<PermissionAssignment>();

    public ICollection<Rpa> CreatedRpas { get; set; } = new List<Rpa>();
    public ICollection<Rpa> ConductedRpas { get; set; } = new List<Rpa>();
    public ICollection<RpaAction> RpaActions { get; set; } = new List<RpaAction>();
    public ICollection<RpaApproval> RpaApprovals { get; set; } = new List<RpaApproval>();
    public ICollection<RpaWorkflowHistory> WorkflowHistoryActions { get; set; }
        = new List<RpaWorkflowHistory>();

    public ICollection<WorkflowTemplate> CreatedWorkflowTemplates { get; set; }
        = new List<WorkflowTemplate>();
}