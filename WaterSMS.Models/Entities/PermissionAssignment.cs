namespace WaterSMS.Models.Entities;

public class PermissionAssignment
{
    public int PermissionAssignmentId { get; set; }
    public int PermissionId { get; set; }
    public int UserId { get; set; }
    public string ScopeType { get; set; } = "Global";
    public int? ScopeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public int? AssignedByUserId { get; set; }
    public DateTime AssignedAt { get; set; }

    public Permission Permission { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? AssignedByUser { get; set; }
    public Department? Department { get; set; }
}