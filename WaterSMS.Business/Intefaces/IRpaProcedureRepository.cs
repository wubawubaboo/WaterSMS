using WaterSMS.Business.DTOs.StoredProcedures;
using WaterSMS.Business.DTOs.Inputs;

namespace WaterSMS.Business.Interfaces;
public interface IRpaProcedureRepository
{
    // RPA workflow
    Task ReviewAsync(int rpaNumber, int userId);

    Task ApproveAsync(
        int rpaNumber,
        int userId,
        string? remarks);

    Task CancelAsync(int rpaNumber, int userId, string? remarks);

    // Recipients
    Task AddMultipleRecipientsAsync(
        int rpaNumber,
        IEnumerable<RpaRecipientInputDto> recipients);

    // SMS
    Task<int> AddSmsAttemptAsync(
        int rpaNumber,
        string phoneNumber,
        int attemptNumber,
        string status,
        string? errorMessage = null);

    // Dashboard
    Task<List<RpaStatusCountDto>> GetRpaStatusCountsAsync();

    Task<List<MonthlyRpaStatsDto>> GetMonthlyRpaStatsAsync(
        int year);

    Task<List<RecentRpaDto>> GetRecentRpasAsync(
        int top = 10);

    Task<List<PendingRpaDto>> GetPendingRpasAsync(
        int top = 10);

    // Reports
    Task<List<RpaByDateRangeDto>> GetRpaByDateRangeAsync(
        DateTime startDate,
        DateTime endDate);

    Task<List<RpaByDepartmentDto>> GetRpaByDepartmentAsync(
        DateTime startDate,
        DateTime endDate);

    Task<List<RpaActionHistoryDto>> GetRpaActionHistoryAsync(
        int rpaNumber);

    Task<List<SmsDeliveryStatusDto>> GetSmsDeliveryStatusAsync(
        DateTime startDate,
        DateTime endDate);
}