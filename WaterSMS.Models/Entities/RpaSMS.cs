namespace WaterSMS.Models.Entities;

public class RpaSms
{
    public int SmsId { get; set; }

    public int RpaNumber { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;

    public int AttemptNumber { get; set; } = 1;

    public string Status { get; set; } = "Pending";

    public DateTime AttemptedAt { get; set; }

    public string? ErrorMessage { get; set; }

    public Rpa Rpa { get; set; } = null!;
}