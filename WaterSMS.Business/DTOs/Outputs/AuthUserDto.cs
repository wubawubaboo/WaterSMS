namespace WaterSMS.Models.DTOs.Outputs;

public class AuthUserDto
{
    public int UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Fullname { get; set; } = string.Empty;

    public List<string> Permissions { get; set; } = new();
}