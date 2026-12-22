namespace WaterSMS.Models.Entities;

public class RpaWorkflowHistory
{
    public long RpaWorkflowHistoryId { get; set; }
    public long RpaWorkflowInstanceId { get; set; }
    public int? FromStepId { get; set; }
    public int? ToStepId { get; set; }
    public string ActionCode { get; set; } = string.Empty;
    public int ActorUserId { get; set; }
    public string? Remarks { get; set; }
    public int ContentVersion { get; set; }
    public DateTime PerformedAt { get; set; }

    public RpaWorkflowInstance Instance { get; set; } = null!;
    public WorkflowStep? FromStep { get; set; }
    public WorkflowStep? ToStep { get; set; }
    public User Actor { get; set; } = null!;
}