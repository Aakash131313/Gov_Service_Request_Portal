namespace Gov_Service_Request_Portal.Core.DTOs;

public record AgencyNoteDto(
    int Id,
    int ServiceRequestId,
    string NoteText,
    string CreatedBy,
    DateTime CreatedAt);
