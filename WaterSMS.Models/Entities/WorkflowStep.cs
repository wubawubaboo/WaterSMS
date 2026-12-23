namespace WaterSMS.Models.Entities;

public class WorkflowStep
{
    public int WorkflowStepId { get; set; }
    public int WorkflowTemplateId { get; set; }
    public string StepCode { get; set; } = string.Empty;
    public string StepName { get; set; } = string.Empty;
    public string? StepDescription { get; set; }
    public int SequenceNumber { get; set; }
    public string ScopeResolution { get; set; } = "OriginDepartment";
    public string PermissionMatchMode { get; set; } = "ANY";
    public string CompletionPolicy { get; set; } = "First";
    public bool IsInitialStep { get; set; }
    public bool IsTerminalStep { get; set; }
    public bool IsEnabled { get; set; } = true;
    public bool IsDeleted { get; set; }

    public WorkflowTemplate WorkflowTemplate { get; set; } = null!;
    public ICollection<WorkflowStepPermission> Permissions { get; set; } = new List<WorkflowStepPermission>();
    public ICollection<WorkflowStepAction> Actions { get; set; } = new List<WorkflowStepAction>();
    public ICollection<WorkflowRoutingRule> RoutingRules { get; set; } = new List<WorkflowRoutingRule>();
    public ICollection<WorkflowTransition> OutgoingTransitions { get; set; } = new List<WorkflowTransition>();
    public ICollection<WorkflowTransition> IncomingTransitions { get; set; } = new List<WorkflowTransition>();
}