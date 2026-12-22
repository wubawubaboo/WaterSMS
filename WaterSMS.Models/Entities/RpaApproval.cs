namespace WaterSMS.Models.Entities;

public class RpaApproval
{
    public long RpaApprovalId { get; set; }
    public long RpaWorkflowInstanceId { get; set; }
    public int WorkflowStepId { get; set; }
    public int ApproverUserId { get; set; }
    public int? DepartmentId { get; set; }
    public int ContentVersion { get; set; }
    public string ApprovalStatus { get; set; } = "Approved";
    public string? Remarks { get; set; }
    public DateTime ApprovedAt { get; set; }

    public RpaWorkflowInstance Instance { get; set; } = null!;
    public WorkflowStep Step { get; set; } = null!;
    public User Approver { get; set; } = null!;
    public Department? Department { get; set; }
}