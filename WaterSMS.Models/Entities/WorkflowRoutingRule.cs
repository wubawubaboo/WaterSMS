namespace WaterSMS.Models.Entities;

public class WorkflowRoutingRule
{
    public int WorkflowRoutingRuleId { get; set; }
    public int WorkflowStepId { get; set; }
    public string RoutingType { get; set; } = "OriginDepartment";
    public int? ConfiguredDepartmentId { get; set; }
    public bool IsActive { get; set; } = true;

    public WorkflowStep WorkflowStep { get; set; } = null!;
    public Department? ConfiguredDepartment { get; set; }
}