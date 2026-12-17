namespace WaterSMS.Models.Entities;

public class Permission
{
    public int PermissionId { get; set; }

    public string PermissionName { get; set; } = string.Empty;

    public string PermissionDescription { get; set; } = string.Empty;

    public ICollection<PermissionMap> PermissionMaps { get; set; }
        = new List<PermissionMap>();
}