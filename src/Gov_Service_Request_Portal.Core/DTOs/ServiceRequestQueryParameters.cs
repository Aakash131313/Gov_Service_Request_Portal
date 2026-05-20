using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.DTOs;

public class ServiceRequestQueryParameters
{
    public RequestStatus? Status { get; set; }

    public string? Category { get; set; }

    public RequestPriority? Priority { get; set; }

    public string? Department { get; set; }
}
