namespace WaterSMS.Models.Entities;

public class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Rpa> OriginatedRpas { get; set; } = new List<Rpa>();
    public ICollection<PermissionAssignment> PermissionAssignments { get; set; }
        = new List<PermissionAssignment>();
    public ICollection<WorkflowRoutingRule> WorkflowRoutingRules { get; set; }
        = new List<WorkflowRoutingRule>();
    public ICollection<RpaApproval> RpaApprovals { get; set; } = new List<RpaApproval>();
}