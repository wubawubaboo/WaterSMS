using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WaterSMS.Business.Interfaces;
using WaterSMS.Business.DTOs.Inputs;
using WaterSMS.Models.Entities;

[ApiController]
[Route("api/rpa-workflow")]
[Authorize]
public class RpaWorkflowController : ControllerBase
{
    private readonly IRpaWorkflowService _service;

    public RpaWorkflowController(IRpaWorkflowService service)
    {
        _service = service;
    }

    // POST api/rpa-workflow/1/review
    [HttpPost("{rpaNumber:int}/review")]
    [Authorize(Policy = "Permission:RPA.Review")]
    public async Task<IActionResult> Review(int rpaNumber)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        await _service.ReviewAsync(rpaNumber, userId.Value);

        return Ok(new
        {
            message = "RPA successfully reviewed."
        });
    }

    // POST api/rpa-workflow/1/approve
    [HttpPost("{rpaNumber:int}/approve")]
    [Authorize(Policy = "Permission:RPA.Approve")]
    public async Task<IActionResult> Approve(
        int rpaNumber,
        [FromBody] RpaApproveDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        await _service.ApproveAsync(
            rpaNumber,
            userId.Value,
            request.Remarks);

        return Ok(new
        {
            message = "RPA successfully approved."
        });
    }

    // POST api/rpa-workflow/1/cancel
    [HttpPost("{rpaNumber:int}/cancel")]
    [Authorize(Policy = "Permission:RPA.Cancel")]
    public async Task<IActionResult> Cancel(
        int rpaNumber,
        [FromBody] RpaCancelDto request)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        await _service.CancelAsync(
            rpaNumber,
            userId.Value,
            request.Remarks);

        return Ok(new
        {
            message = "RPA successfully cancelled."
        });
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var id)
            ? id
            : null;
    }
}