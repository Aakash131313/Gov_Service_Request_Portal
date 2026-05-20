using Microsoft.AspNetCore.Mvc;

namespace Gov_Service_Request_Portal.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "Gov_Service_Request_Portal.Api",
            timestampUtc = DateTime.UtcNow
        });
    }
}
