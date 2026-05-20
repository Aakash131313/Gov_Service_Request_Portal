using System.ComponentModel.DataAnnotations;
using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.DTOs;

public class UpdateRequestStatusDto : IValidatableObject
{
    [Required]
    public RequestStatus Status { get; set; }

    [StringLength(2000)]
    public string? ResolutionNotes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Enum.IsDefined(Status))
        {
            yield return new ValidationResult("Status must be a valid request status.", [nameof(Status)]);
        }
    }
}
