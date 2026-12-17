using WaterSMS.Business.Interfaces;
using WaterSMS.Business.DTOs.StoredProcedures;

namespace WaterSMS.Business.Services;

public class DashboardService : IDashboardService
{
    private readonly IRpaProcedureRepository _repository;

    public DashboardService(IRpaProcedureRepository repository)
    {
        _repository = repository;
    }

    public Task<List<RpaStatusCountDto>> GetStatusCountsAsync()
        => _repository.GetRpaStatusCountsAsync();

    public Task<List<MonthlyRpaStatsDto>> GetMonthlyStatsAsync(int year)
        => _repository.GetMonthlyRpaStatsAsync(year);

    public Task<List<RecentRpaDto>> GetRecentRpasAsync(int top)
        => _repository.GetRecentRpasAsync(top);

    public Task<List<PendingRpaDto>> GetPendingRpasAsync(int top)
        => _repository.GetPendingRpasAsync(top);
}