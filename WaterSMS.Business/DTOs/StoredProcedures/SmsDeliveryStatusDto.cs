namespace WaterSMS.Business.DTOs.StoredProcedures;
public class SmsDeliveryStatusDto
{
    public int Rpa_Number { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Total_Attempts { get; set; }
}