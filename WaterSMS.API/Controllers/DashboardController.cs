using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaterSMS.Business.Interfaces;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    [HttpGet("status-counts")]
    public async Task<IActionResult> GetStatusCounts()
    {
        var result = await _service.GetStatusCountsAsync();
        return Ok(result);
    }

    [HttpGet("monthly-stats/{year:int}")]
    public async Task<IActionResult> GetMonthlyStats(int year)
    {
        var result = await _service.GetMonthlyStatsAsync(year);
        return Ok(result);
    }

    [HttpGet("recent")]
    public async Task<IActionResult> GetRecentRpas(
        [FromQuery] int top = 10)
    {
        var result = await _service.GetRecentRpasAsync(top);
        return Ok(result);
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingRpas(
        [FromQuery] int top = 10)
    {
        var result = await _service.GetPendingRpasAsync(top);
        return Ok(result);
    }
}