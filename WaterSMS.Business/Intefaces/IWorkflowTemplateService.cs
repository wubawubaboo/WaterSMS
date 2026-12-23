using WaterSMS.Business.DTOs.Inputs;
using WaterSMS.Business.DTOs.Outputs;

namespace WaterSMS.Business.Interfaces;

public interface IWorkflowTemplateService
{
    Task<IReadOnlyList<WorkflowStepDto>> GetStepsAsync(int workflowTemplateId);

    Task<WorkflowStepDto> AddStepAsync(
        int workflowTemplateId,
        CreateWorkflowStepDto request);

    Task<WorkflowStepDto> UpdateStepAsync(
        int workflowTemplateId,
        int workflowStepId,
        UpdateWorkflowStepDto request);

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
