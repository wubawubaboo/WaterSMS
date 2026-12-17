namespace WaterSMS.Models.Entities;

public class RpaAction
{
    public int RpaActionId { get; set; }

    public int RpaNumber { get; set; }

    public string Action { get; set; } = string.Empty;

    public int UserId { get; set; }

    public DateTime DateDone { get; set; }

    public Rpa Rpa { get; set; } = null!;

    public User User { get; set; } = null!;
}