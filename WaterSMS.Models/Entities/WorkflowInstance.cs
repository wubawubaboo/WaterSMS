namespace WaterSMS.Models.Entities;

public class RpaWorkflowInstance
{
    public long RpaWorkflowInstanceId { get; set; }
    public int RpaNumber { get; set; }
    public int WorkflowTemplateVersionId { get; set; }
    public int? CurrentStepId { get; set; }
    public string WorkflowStatus { get; set; } = "InProgress";
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Rpa Rpa { get; set; } = null!;
    public WorkflowTemplateVersion TemplateVersion { get; set; } = null!;
    public WorkflowStep? CurrentStep { get; set; }
    public ICollection<RpaWorkflowHistory> History { get; set; } = new List<RpaWorkflowHistory>();
    public ICollection<RpaApproval> Approvals { get; set; } = new List<RpaApproval>();
}