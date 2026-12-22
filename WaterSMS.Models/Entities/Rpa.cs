namespace WaterSMS.Models.Entities;

public class Rpa
{
    public int RpaNumber { get; set; }
    public string Subject { get; set; } = string.Empty;
    public DateTime ActivityDateTime { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public string? Remarks { get; set; }

    public int CreatedByUserId { get; set; }
    public int OriginDepartmentId { get; set; }
    public int ContentVersion { get; set; } = 1;

    public int? ConductorId { get; set; }
    public DateTime? DateTimeReceived { get; set; }
    public DateTime? DateTimePosted { get; set; }

    public User CreatedByUser { get; set; } = null!;
    public Department OriginDepartment { get; set; } = null!;
    public User? Conductor { get; set; }

    public RpaWorkflowInstance? WorkflowInstance { get; set; }

    public ICollection<RpaAction> RpaActions { get; set; } = new List<RpaAction>();
    public ICollection<Recipient> Recipients { get; set; } = new List<Recipient>();
    public ICollection<RpaSms> RpaSms { get; set; } = new List<RpaSms>();
}