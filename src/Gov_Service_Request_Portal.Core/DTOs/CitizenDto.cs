using System.ComponentModel.DataAnnotations;

namespace Gov_Service_Request_Portal.Core.DTOs;

public record CitizenDto(
    int Id,
    string FirstName,
    string LastName,
    [property: EmailAddress]
    string Email,
    [property: Phone]
    string? PhoneNumber,
    string? MailingAddress);
