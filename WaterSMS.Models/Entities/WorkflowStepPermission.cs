namespace WaterSMS.Models.Entities;
public class WorkflowStepPermission
{
    public int WorkflowStepPermissionId { get; set; }
    public int WorkflowStepId { get; set; }
    public int PermissionId { get; set; }

    public WorkflowStep Step { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}