using WaterSMS.Business.Interfaces;
using WaterSMS.Business.DTOs.Inputs;

namespace WaterSMS.Business.Services;

public class RpaWorkflowService : IRpaWorkflowService
{
    private readonly IRpaProcedureRepository _repository;

    public RpaWorkflowService(
        IRpaProcedureRepository repository)
    {
        _repository = repository;
    }

    public Task ReviewAsync(int rpaNumber, int userId)
    {
        return _repository.ReviewAsync(rpaNumber, userId);
    }

    public Task ApproveAsync(int rpaNumber, int userId, string? remarks)
    {
        return _repository.ApproveAsync(
            rpaNumber,
            userId,
            remarks);
    }

    public Task CancelAsync(int rpaNumber, int userId, string? remarks)
    {
        return _repository.CancelAsync(rpaNumber, userId, remarks);
    }

    public Task AddMultipleRecipientsAsync(
        int rpaNumber,
        IEnumerable<RpaRecipientInputDto> recipients)
    {
        return _repository.AddMultipleRecipientsAsync(
            rpaNumber,
            recipients);
    }

    public Task<int> AddSmsAttemptAsync(
        int rpaNumber,
        string phoneNumber,
        int attemptNumber,
        string status,
        string? errorMessage = null)
    {
        return _repository.AddSmsAttemptAsync(
            rpaNumber,
            phoneNumber,
            attemptNumber,
            status,
            errorMessage);
    }
}