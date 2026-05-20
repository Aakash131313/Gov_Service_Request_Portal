using Gov_Service_Request_Portal.Core.DTOs;
using Gov_Service_Request_Portal.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gov_Service_Request_Portal.Api.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController(IServiceRequestService requestService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ServiceRequestDto>>> GetRequests(
        [FromQuery] ServiceRequestQueryParameters query,
        CancellationToken cancellationToken)
    {
        var requests = await requestService.GetRequestsAsync(query, cancellationToken);
        return Ok(requests);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceRequestDto>> GetRequest(int id, CancellationToken cancellationToken)
    {
        var request = await requestService.GetRequestByIdAsync(id, cancellationToken);

        return request is null ? NotFound() : Ok(request);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceRequestDto>> CreateRequest(
        CreateServiceRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var createdRequest = await requestService.CreateRequestAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetRequest), new { id = createdRequest.Id }, createdRequest);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ServiceRequestDto>> UpdateRequest(
        int id,
        UpdateServiceRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updatedRequest = await requestService.UpdateRequestAsync(id, request, cancellationToken);
            return updatedRequest is null ? NotFound() : Ok(updatedRequest);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRequest(int id, CancellationToken cancellationToken)
    {
        var deleted = await requestService.DeleteRequestAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
