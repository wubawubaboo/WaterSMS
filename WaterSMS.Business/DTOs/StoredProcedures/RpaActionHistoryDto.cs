namespace WaterSMS.Business.DTOs.StoredProcedures;
public class RpaActionHistoryDto
{
    public int Rpa_Action_Id { get; set; }
    public int? Rpa_Number { get; set; }
    public string Rpa_Action { get; set; } = string.Empty;
    public int? User_Id { get; set; }
    public string? Fullname { get; set; }
    public string? Position { get; set; }
    public string? Department_Name { get; set; }
    public DateTime Date_Done { get; set; }
}