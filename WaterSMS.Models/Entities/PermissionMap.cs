namespace WaterSMS.Models.Entities;

public class PermissionMap
{
    public int UserId { get; set; }

    public int PermissionId { get; set; }

    public User User { get; set; } = null!;

    public Permission Permission { get; set; } = null!;
}