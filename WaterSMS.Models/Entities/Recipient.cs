namespace WaterSMS.Models.Entities;

public class Recipient
{
    public int RecipientId { get; set; }

    public int RpaNumber { get; set; }

    public int? ZoneMbrId { get; set; }

    public int? AccountId { get; set; }

    public Rpa Rpa { get; set; } = null!;

    public ZoneMbr? ZoneMbr { get; set; }

    public Account? Account { get; set; }
}