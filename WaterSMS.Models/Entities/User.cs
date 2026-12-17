namespace WaterSMS.Models.Entities;

public class User
{
    public int UserId { get; set; }

    public string Fullname { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    public string Position { get; set; } = string.Empty;

    // Authentication
    public string? PasswordHash { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Department Department { get; set; } = null!;

    public ICollection<PermissionMap> PermissionMaps { get; set; }
        = new List<PermissionMap>();

    public ICollection<Rpa> ConductedRpas { get; set; }
        = new List<Rpa>();

    public ICollection<RpaAction> RpaActions { get; set; }
        = new List<RpaAction>();

    public ICollection<DepartmentHead> DepartmentHeads { get; set; }
        = new List<DepartmentHead>();
}