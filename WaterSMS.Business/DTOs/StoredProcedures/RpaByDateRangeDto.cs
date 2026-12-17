namespace WaterSMS.Business.DTOs.StoredProcedures;
public class RpaByDateRangeDto
{
    public int Rpa_Number { get; set; }
    public string Subject { get; set; } = string.Empty;
    public DateTime Activity_Date_Time { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? Date_Time_Received { get; set; }
    public DateTime? Date_Time_Posted { get; set; }
    public string? Remarks { get; set; }
    public int? Conductor_Id { get; set; }
    public string? Conductor_Fullname { get; set; }
}