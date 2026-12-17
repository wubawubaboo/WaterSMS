namespace WaterSMS.Models.Entities;

public class Rpa
{
    public int RpaNumber { get; set; }

    public string Subject { get; set; } = string.Empty;

    public DateTime ActivityDateTime { get; set; }

    public string Message { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";

    public string? Remarks { get; set; }

    public int? ConductorId { get; set; }

    public DateTime? DateTimeReceived { get; set; }

    public DateTime? DateTimePosted { get; set; }

    // Navigation properties
    public User? Conductor { get; set; }

    public ICollection<RpaAction> RpaActions { get; set; }
        = new List<RpaAction>();

    public ICollection<Recipient> Recipients { get; set; }
        = new List<Recipient>();

    public ICollection<RpaSms> RpaSms { get; set; }
        = new List<RpaSms>();
}