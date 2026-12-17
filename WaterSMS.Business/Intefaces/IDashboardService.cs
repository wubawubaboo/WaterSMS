using WaterSMS.Business.DTOs.StoredProcedures;

namespace WaterSMS.Business.Interfaces;
public interface IDashboardService
{
    Task<List<RpaStatusCountDto>> GetStatusCountsAsync();

    Task<List<MonthlyRpaStatsDto>> GetMonthlyStatsAsync(int year);

    Task<List<RecentRpaDto>> GetRecentRpasAsync(int top);

    Task<List<PendingRpaDto>> GetPendingRpasAsync(int top);
}