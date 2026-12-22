namespace WaterSMS.Models.Entities;

public class WorkflowTemplate
{
    public int WorkflowTemplateId { get; set; }
    public string TemplateCode { get; set; } = string.Empty;
    public string TemplateName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public User? CreatedByUser { get; set; }
    public ICollection<WorkflowTemplateVersion> Versions { get; set; } = new List<WorkflowTemplateVersion>();
}