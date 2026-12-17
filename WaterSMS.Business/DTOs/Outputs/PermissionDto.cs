namespace WaterSMS.Models.DTOs.Outputs;

public class PermissionDto
{
    public int PermissionId { get; set; }

    public string PermissionName { get; set; } = string.Empty;

    public string PermissionDescription { get; set; } = string.Empty;
}