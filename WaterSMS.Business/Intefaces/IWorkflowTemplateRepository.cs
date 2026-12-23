using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Interfaces;

public interface IWorkflowTemplateRepository
{
    Task<List<WorkflowStep>> GetStepsAsync(int workflowTemplateId);

    Task<bool> WorkflowTemplateExistsAsync(int workflowTemplateId);

    Task<WorkflowStep?> GetStepAsync(
        int workflowTemplateId,
        int workflowStepId);

    Task<bool> StepCodeExistsAsync(
        int workflowTemplateId,
        string stepCode,
        int? excludingWorkflowStepId = null);

    Task<bool> SequenceNumberExistsAsync(
        int workflowTemplateId,
        int sequenceNumber,
        int? excludingWorkflowStepId = null);

    Task AddStepAsync(WorkflowStep step);

    Task SaveStepAsync(WorkflowStep step);

    Task SetStepEnabledAsync(
        int workflowTemplateId,
        int workflowStepId,
        bool isEnabled,
        int actorUserId);

    Task DeleteStepAsync(
        int workflowTemplateId,
        int workflowStepId,
        int actorUserId);
}
