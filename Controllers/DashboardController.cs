using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(DashboardService service) : ControllerBase
{
    [HttpGet("summary")]
    [HttpGet("getDashboardSummary", Order = 1)]
    public ActionResult<DashboardSummaryDto> GetSummary()
    {
        return Ok(service.GetSummary());
    }
}
