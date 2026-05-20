using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.DTOs;

public record ServiceRequestDto(
    int Id,
    int CitizenId,
    string CitizenName,
    string Title,
    string Description,
    int RequestCategoryId,
    string Category,
    RequestStatus Status,
    RequestPriority Priority,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string? AssignedDepartment,
    string? ResolutionNotes,
    IReadOnlyCollection<AgencyNoteDto> AgencyNotes);
