using System.ComponentModel.DataAnnotations;
using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.DTOs;

public class CreateServiceRequestDto
{
    [Required]
    public int CitizenId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public int RequestCategoryId { get; set; }

    [Required]
    public RequestPriority Priority { get; set; } = RequestPriority.Medium;

    public string? AssignedDepartment { get; set; }
}
