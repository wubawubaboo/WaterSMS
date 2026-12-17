namespace WaterSMS.Business.DTOs.StoredProcedures;
public class RpaByDepartmentDto
{
    public int Department_Id { get; set; }
    public string? Department_Name { get; set; }
    public int Total_Rpas { get; set; }
    public int Pending_Count { get; set; }
    public int Completed_Count { get; set; }
    public int Extended_Count { get; set; }
    public int Cancelled_Count { get; set; }
}