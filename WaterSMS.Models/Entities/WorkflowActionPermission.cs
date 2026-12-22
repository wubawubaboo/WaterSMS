namespace WaterSMS.Models.Entities;

public class WorkflowActionPermission
{
    public int WorkflowActionPermissionId { get; set; }
    public int WorkflowStepActionId { get; set; }
    public int PermissionId { get; set; }

    public WorkflowStepAction WorkflowStepAction { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}