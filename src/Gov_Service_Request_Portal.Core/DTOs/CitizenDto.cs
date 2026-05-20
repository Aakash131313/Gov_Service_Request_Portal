namespace Gov_Service_Request_Portal.Core.DTOs;

public record CitizenDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    string? MailingAddress);
