using WaterSMS.Business.DTOs.Inputs;

namespace WaterSMS.Business.Interfaces;

public interface IRpaWorkflowService
{
    Task ReviewAsync(int rpaNumber, int userId);

    Task ApproveAsync(
        int rpaNumber,
        int userId,
        string? remarks);

    Task CancelAsync(int rpaNumber, int userId, string? remarks);

    Task AddMultipleRecipientsAsync(
        int rpaNumber,
        IEnumerable<RpaRecipientInputDto> recipients);

    Task<int> AddSmsAttemptAsync(
        int rpaNumber,
        string phoneNumber,
        int attemptNumber,
        string status,
        string? errorMessage = null);
}