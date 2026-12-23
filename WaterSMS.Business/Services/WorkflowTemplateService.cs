using WaterSMS.Business.DTOs.Inputs;
using WaterSMS.Business.DTOs.Outputs;
using WaterSMS.Business.Interfaces;
using WaterSMS.Models.Entities;

namespace WaterSMS.Business.Services;

public class WorkflowTemplateService : IWorkflowTemplateService
{
    private readonly IWorkflowTemplateRepository _repository;

    public WorkflowTemplateService(IWorkflowTemplateRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<WorkflowStepDto>> GetStepsAsync(
        int workflowTemplateId)
    {
        if (!await _repository.WorkflowTemplateExistsAsync(workflowTemplateId))
            throw new KeyNotFoundException("Workflow template was not found.");

        var steps = await _repository.GetStepsAsync(workflowTemplateId);
        return steps.Select(ToDto).ToList();
    }

    public async Task<WorkflowStepDto> AddStepAsync(
        int workflowTemplateId,
        CreateWorkflowStepDto request)
    {
        if (!await _repository.WorkflowTemplateExistsAsync(workflowTemplateId))
            throw new KeyNotFoundException("Workflow template was not found.");

        var stepCode = request.StepCode.Trim();
        var stepName = request.StepName.Trim();
        if (stepCode.Length == 0 || stepName.Length == 0)
            throw new ArgumentException("Step code and name are required.");

        if (await _repository.StepCodeExistsAsync(workflowTemplateId, stepCode))
            throw new InvalidOperationException("Step code already exists in this template.");

        if (await _repository.SequenceNumberExistsAsync(
                workflowTemplateId,
                request.SequenceNumber))
            throw new InvalidOperationException(
                "Sequence number already exists in this template.");

        var step = new WorkflowStep
        {
            WorkflowTemplateId = workflowTemplateId,
            StepCode = stepCode,
            StepName = stepName,
            StepDescription = request.StepDescription?.Trim(),
            SequenceNumber = request.SequenceNumber,
            ScopeResolution = request.ScopeResolution,
            PermissionMatchMode = request.PermissionMatchMode,
            CompletionPolicy = request.CompletionPolicy,
            IsInitialStep = request.IsInitialStep,
            IsTerminalStep = request.IsTerminalStep,
            IsEnabled = true
        };

        await _repository.AddStepAsync(step);
        return ToDto(step);
    }

    public async Task<WorkflowStepDto> UpdateStepAsync(
        int workflowTemplateId,
        int workflowStepId,
        UpdateWorkflowStepDto request)
    {
        var step = await GetStepOrThrowAsync(workflowTemplateId, workflowStepId);
        var stepName = request.StepName.Trim();
        if (stepName.Length == 0)
            throw new ArgumentException("Step name is required.");

        if (await _repository.SequenceNumberExistsAsync(
                workflowTemplateId,
                request.SequenceNumber,
                workflowStepId))
            throw new InvalidOperationException(
                "Sequence number already exists in this template.");

        if (request.IsInitialStep)
        {
            var otherInitialStep = (await _repository.GetStepsAsync(workflowTemplateId))
                .FirstOrDefault(candidate =>
                    candidate.IsInitialStep &&
                    candidate.WorkflowStepId != workflowStepId);

            if (otherInitialStep != null)
                throw new InvalidOperationException(
                    "This template already has an initial step.");
        }

        step.StepName = stepName;
        step.StepDescription = request.StepDescription?.Trim();
        step.SequenceNumber = request.SequenceNumber;
        step.ScopeResolution = request.ScopeResolution;
        step.PermissionMatchMode = request.PermissionMatchMode;
        step.CompletionPolicy = request.CompletionPolicy;
        step.IsInitialStep = request.IsInitialStep;
        step.IsTerminalStep = request.IsTerminalStep;

        await _repository.SaveStepAsync(step);
        return ToDto(step);
    }

    public Task SetStepEnabledAsync(
        int workflowTemplateId,
        int workflowStepId,
        bool isEnabled,
        int actorUserId)
    {
        return SetStepEnabledIfExistsAsync(
            workflowTemplateId,
            workflowStepId,
            isEnabled,
            actorUserId);
    }

    private async Task SetStepEnabledIfExistsAsync(
        int workflowTemplateId,
        int workflowStepId,
        bool isEnabled,
        int actorUserId)
    {
        await GetStepOrThrowAsync(workflowTemplateId, workflowStepId);
        await _repository.SetStepEnabledAsync(
            workflowTemplateId,
            workflowStepId,
            isEnabled,
            actorUserId);
    }

    public async Task DeleteStepAsync(
        int workflowTemplateId,
        int workflowStepId,
        int actorUserId)
    {
        await GetStepOrThrowAsync(workflowTemplateId, workflowStepId);
        await _repository.DeleteStepAsync(
            workflowTemplateId,
            workflowStepId,
            actorUserId);
    }

    private async Task<WorkflowStep> GetStepOrThrowAsync(
        int workflowTemplateId,
        int workflowStepId)
    {
        return await _repository.GetStepAsync(workflowTemplateId, workflowStepId)
            ?? throw new KeyNotFoundException("Workflow step was not found.");
    }

    private static WorkflowStepDto ToDto(WorkflowStep step)
    {
        return new WorkflowStepDto
        {
            WorkflowStepId = step.WorkflowStepId,
            WorkflowTemplateId = step.WorkflowTemplateId,
            StepCode = step.StepCode,
            StepName = step.StepName,
            StepDescription = step.StepDescription,
            SequenceNumber = step.SequenceNumber,
            ScopeResolution = step.ScopeResolution,
            PermissionMatchMode = step.PermissionMatchMode,
            CompletionPolicy = step.CompletionPolicy,
            IsInitialStep = step.IsInitialStep,
            IsTerminalStep = step.IsTerminalStep,
            IsEnabled = step.IsEnabled
        };
    }
}
