namespace WaterSMS.Models.Entities;

public class ZoneMbr
{
    public int ZoneMbrId { get; set; }

    public int? ZoneMbrNumber { get; set; }

    public int? Zone { get; set; }

    public int? Mdr { get; set; }

    public string? Barangay { get; set; }

    public ICollection<Account> Accounts { get; set; }
        = new List<Account>();

    public ICollection<Recipient> Recipients { get; set; }
        = new List<Recipient>();
}