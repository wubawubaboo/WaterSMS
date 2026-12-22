namespace WaterSMS.Models.Entities;

public class WorkflowStepAction
{
    public int WorkflowStepActionId { get; set; }
    public int WorkflowStepId { get; set; }
    public string ActionCode { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
    public bool RequiresRemarks { get; set; }
    public bool IsEnabled { get; set; } = true;

    public WorkflowStep Step { get; set; } = null!;
    public ICollection<WorkflowActionPermission> Permissions { get; set; } = new List<WorkflowActionPermission>();
}