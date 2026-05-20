using Gov_Service_Request_Portal.Core.Common;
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
        var result = await requestService.CreateRequestAsync(request, cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetRequest), new { id = result.Value!.Id }, result.Value)
            : ToErrorResult(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ServiceRequestDto>> UpdateRequest(
        int id,
        UpdateServiceRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await requestService.UpdateRequestAsync(id, request, GetUserRole(), cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : ToErrorResult(result);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<ServiceRequestDto>> UpdateRequestStatus(
        int id,
        UpdateRequestStatusDto request,
        CancellationToken cancellationToken)
    {
        var result = await requestService.UpdateRequestStatusAsync(id, request, GetUserRole(), cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : ToErrorResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRequest(int id, CancellationToken cancellationToken)
    {
        var deleted = await requestService.DeleteRequestAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    private string? GetUserRole()
    {
        return Request.Headers.TryGetValue("X-User-Role", out var role)
            ? role.FirstOrDefault()
            : null;
    }

    private ActionResult<ServiceRequestDto> ToErrorResult(ServiceResult<ServiceRequestDto> result)
    {
        var response = new { message = result.ErrorMessage };

        return result.ErrorType switch
        {
            OperationErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, response),
            OperationErrorType.NotFound => NotFound(response),
            _ => BadRequest(response)
        };
    }
}
