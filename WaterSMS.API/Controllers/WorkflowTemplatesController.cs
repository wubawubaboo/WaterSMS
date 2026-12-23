using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaterSMS.Business.DTOs.Inputs;
using WaterSMS.Business.Interfaces;

namespace WaterSMS.API.Controllers;

[ApiController]
[Route("api/workflow-templates/{workflowTemplateId:int}/steps")]
[Authorize(Policy = "Permission:Workflow.Template.Manage")]
public class WorkflowTemplatesController : ControllerBase
{
    private readonly IWorkflowTemplateService _service;

    public WorkflowTemplatesController(IWorkflowTemplateService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetSteps(int workflowTemplateId)
    {
        try
        {
            return Ok(await _service.GetStepsAsync(workflowTemplateId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> AddStep(
        int workflowTemplateId,
        [FromBody] CreateWorkflowStepDto request)
    {
        try
        {
            var step = await _service.AddStepAsync(workflowTemplateId, request);
            return StatusCode(StatusCodes.Status201Created, step);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{workflowStepId:int}")]
    public async Task<IActionResult> UpdateStep(
        int workflowTemplateId,
        int workflowStepId,
        [FromBody] UpdateWorkflowStepDto request)
    {
        try
        {
            return Ok(await _service.UpdateStepAsync(
                workflowTemplateId,
                workflowStepId,
                request));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{workflowStepId:int}/enabled")]
    public async Task<IActionResult> SetStepEnabled(
        int workflowTemplateId,
        int workflowStepId,
        [FromBody] SetWorkflowStepEnabledDto request)
    {
        var actorUserId = GetCurrentUserId();
        if (actorUserId == null)
            return Unauthorized();

        try
        {
            await _service.SetStepEnabledAsync(
                workflowTemplateId,
                workflowStepId,
                request.IsEnabled,
                actorUserId.Value);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }

        return NoContent();
    }

    [HttpDelete("{workflowStepId:int}")]
    public async Task<IActionResult> DeleteStep(
        int workflowTemplateId,
        int workflowStepId)
    {
        var actorUserId = GetCurrentUserId();
        if (actorUserId == null)
            return Unauthorized();

        try
        {
            await _service.DeleteStepAsync(
                workflowTemplateId,
                workflowStepId,
                actorUserId.Value);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }

        return NoContent();
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userId, out var id) ? id : null;
    }
}
