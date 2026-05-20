using Gov_Service_Request_Portal.Core.DTOs;
using Gov_Service_Request_Portal.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gov_Service_Request_Portal.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(IReportService reportService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<SummaryReportDto>> GetSummary(CancellationToken cancellationToken)
    {
        var summary = await reportService.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }
}
