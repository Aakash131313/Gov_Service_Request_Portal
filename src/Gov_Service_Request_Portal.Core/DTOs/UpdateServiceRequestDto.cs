using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.DTOs;

public class UpdateServiceRequestDto
{
    public string? Title { get; set; }

    public string? Description { get; set; }

    public int? RequestCategoryId { get; set; }

    public RequestStatus? Status { get; set; }

    public RequestPriority? Priority { get; set; }

    public string? AssignedDepartment { get; set; }

    public string? ResolutionNotes { get; set; }
}
