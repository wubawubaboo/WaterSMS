namespace WaterSMS.Models.Entities;

public class WorkflowTemplateVersion
{
    public int WorkflowTemplateVersionId { get; set; }
    public int WorkflowTemplateId { get; set; }
    public int VersionNumber { get; set; }
    public string VersionStatus { get; set; } = "Draft";
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public WorkflowTemplate WorkflowTemplate { get; set; } = null!;
    public ICollection<WorkflowStep> Steps { get; set; } = new List<WorkflowStep>();
    public ICollection<WorkflowTransition> Transitions { get; set; } = new List<WorkflowTransition>();
    public ICollection<RpaWorkflowInstance> Instances { get; set; } = new List<RpaWorkflowInstance>();
}