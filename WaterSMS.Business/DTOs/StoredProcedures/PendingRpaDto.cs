namespace WaterSMS.Business.DTOs.StoredProcedures;
public class PendingRpaDto
{
    public int Rpa_Number { get; set; }
    public string Subject { get; set; } = string.Empty;
    public DateTime Activity_Date_Time { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? Conductor_Id { get; set; }
    public string? Conductor_Fullname { get; set; }
}