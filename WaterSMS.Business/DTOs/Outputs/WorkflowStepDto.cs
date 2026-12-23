namespace WaterSMS.Business.DTOs.Outputs;

public class WorkflowStepDto
{
    public int WorkflowStepId { get; set; }
    public int WorkflowTemplateId { get; set; }
    public string StepCode { get; set; } = string.Empty;
    public string StepName { get; set; } = string.Empty;
    public string? StepDescription { get; set; }
    public int SequenceNumber { get; set; }
    public string ScopeResolution { get; set; } = string.Empty;
    public string PermissionMatchMode { get; set; } = string.Empty;
    public string CompletionPolicy { get; set; } = string.Empty;
    public bool IsInitialStep { get; set; }
    public bool IsTerminalStep { get; set; }
    public bool IsEnabled { get; set; }
}
