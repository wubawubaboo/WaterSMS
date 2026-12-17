namespace WaterSMS.Business.DTOs.StoredProcedures;
public class MonthlyRpaStatsDto
{
    public int Month { get; set; }
    public string Month_Name { get; set; } = string.Empty;
    public int Total { get; set; }
}