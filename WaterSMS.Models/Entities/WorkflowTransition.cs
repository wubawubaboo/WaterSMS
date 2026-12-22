namespace WaterSMS.Models.Entities;

public class WorkflowTransition
{
    public int WorkflowTransitionId { get; set; }
    public int WorkflowTemplateVersionId { get; set; }
    public int FromStepId { get; set; }
    public int? ToStepId { get; set; }
    public string TransitionCode { get; set; } = string.Empty;
    public string TransitionName { get; set; } = string.Empty;
    public string TransitionType { get; set; } = string.Empty;
    public bool RequiresRemarks { get; set; }

    public WorkflowTemplateVersion WorkflowTemplateVersion { get; set; } = null!;
    public WorkflowStep FromStep { get; set; } = null!;
    public WorkflowStep? ToStep { get; set; }
}