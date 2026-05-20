using System.ComponentModel.DataAnnotations;
using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.DTOs;

public class ServiceRequestQueryParameters : IValidatableObject
{
    public RequestStatus? Status { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    public RequestPriority? Priority { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Status.HasValue && !Enum.IsDefined(Status.Value))
        {
            yield return new ValidationResult("Status must be a valid request status.", [nameof(Status)]);
        }

        if (Priority.HasValue && !Enum.IsDefined(Priority.Value))
        {
            yield return new ValidationResult("Priority must be a valid request priority.", [nameof(Priority)]);
        }
    }
}
