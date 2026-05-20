using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.Entities;

public class ServiceRequest
{
    public int Id { get; set; }

    public int CitizenId { get; set; }

    public Citizen? Citizen { get; set; }

    public required string Title { get; set; }

    public required string Description { get; set; }

    public int RequestCategoryId { get; set; }

    public RequestCategory? Category { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Submitted;

    public RequestPriority Priority { get; set; } = RequestPriority.Medium;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? AssignedDepartment { get; set; }

    public string? ResolutionNotes { get; set; }

    public ICollection<AgencyNote> AgencyNotes { get; set; } = new List<AgencyNote>();
}
