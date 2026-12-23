using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using WaterSMS.Business.Interfaces;
using WaterSMS.Data.Context;
using WaterSMS.Models.Entities;

namespace WaterSMS.Data.Repositories;

public class WorkflowTemplateRepository : IWorkflowTemplateRepository
{
    private readonly AppDbContext _context;

    public WorkflowTemplateRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<WorkflowStep>> GetStepsAsync(int workflowTemplateId)
    {
        return _context.WorkflowSteps
            .AsNoTracking()
            .Where(step =>
                step.WorkflowTemplateId == workflowTemplateId &&
                !step.IsDeleted)
            .OrderBy(step => step.SequenceNumber)
            .ToListAsync();
    }

    public Task<bool> WorkflowTemplateExistsAsync(int workflowTemplateId)
    {
        return _context.WorkflowTemplates
            .AnyAsync(template => template.WorkflowTemplateId == workflowTemplateId);
    }

    public Task<WorkflowStep?> GetStepAsync(
        int workflowTemplateId,
        int workflowStepId)
    {
        return _context.WorkflowSteps
            .FirstOrDefaultAsync(step =>
                step.WorkflowTemplateId == workflowTemplateId &&
                step.WorkflowStepId == workflowStepId &&
                !step.IsDeleted);
    }

    public Task<bool> StepCodeExistsAsync(
        int workflowTemplateId,
        string stepCode,
        int? excludingWorkflowStepId = null)
    {
        return _context.WorkflowSteps.AnyAsync(step =>
            step.WorkflowTemplateId == workflowTemplateId &&
            !step.IsDeleted &&
            step.StepCode == stepCode &&
            (!excludingWorkflowStepId.HasValue ||
             step.WorkflowStepId != excludingWorkflowStepId.Value));
    }

    public Task<bool> SequenceNumberExistsAsync(
        int workflowTemplateId,
        int sequenceNumber,
        int? excludingWorkflowStepId = null)
    {
        return _context.WorkflowSteps.AnyAsync(step =>
            step.WorkflowTemplateId == workflowTemplateId &&
            !step.IsDeleted &&
            step.SequenceNumber == sequenceNumber &&
            (!excludingWorkflowStepId.HasValue ||
             step.WorkflowStepId != excludingWorkflowStepId.Value));
    }

    public async Task AddStepAsync(WorkflowStep step)
    {
        _context.WorkflowSteps.Add(step);
        await _context.SaveChangesAsync();
    }

    public async Task SaveStepAsync(WorkflowStep step)
    {
        await _context.SaveChangesAsync();
    }

    public Task SetStepEnabledAsync(
        int workflowTemplateId,
        int workflowStepId,
        bool isEnabled,
        int actorUserId)
    {
        return ExecuteStepAvailabilityAsync(
            $@"EXEC dbo.sp_WorkflowStep_SetEnabled
                @WorkflowTemplateId = {workflowTemplateId},
                @WorkflowStepId = {workflowStepId},
                @IsEnabled = {isEnabled},
                @ActorUserId = {actorUserId}");
    }

    public Task DeleteStepAsync(
        int workflowTemplateId,
        int workflowStepId,
        int actorUserId)
    {
        return ExecuteStepAvailabilityAsync(
            $@"EXEC dbo.sp_WorkflowStep_Delete
                @WorkflowTemplateId = {workflowTemplateId},
                @WorkflowStepId = {workflowStepId},
                @ActorUserId = {actorUserId}");
    }

    private async Task ExecuteStepAvailabilityAsync(FormattableString command)
    {
        try
        {
            await _context.Database.ExecuteSqlInterpolatedAsync(command);
        }
        catch (SqlException ex) when (ex.Number == 52021)
        {
            throw new KeyNotFoundException(
                "Workflow step was not found in this template.",
                ex);
        }
        catch (SqlException ex) when (ex.Number == 52022 || ex.Number == 52023)
        {
            throw new InvalidOperationException(ex.Message, ex);
        }
    }
}
