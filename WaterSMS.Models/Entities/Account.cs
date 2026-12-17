namespace WaterSMS.Models.Entities;

public class Account
{
    public int AccountId { get; set; }

    public string? AccountName { get; set; }

    public string Address { get; set; } = string.Empty;

    public int ZoneMbrId { get; set; }

    public ZoneMbr ZoneMbr { get; set; } = null!;

    public ICollection<Recipient> Recipients { get; set; }
        = new List<Recipient>();
}