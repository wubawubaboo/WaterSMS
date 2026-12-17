using System.ComponentModel.DataAnnotations;

namespace WaterSMS.Models.DTOs.Inputs;

public class CreateUserDto
{
    [Required]
    [StringLength(150)]
    public string Fullname { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Position { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    public List<int> PermissionIds { get; set; } = new();
}