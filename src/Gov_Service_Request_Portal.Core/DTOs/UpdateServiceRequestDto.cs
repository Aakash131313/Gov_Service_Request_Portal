using System.ComponentModel.DataAnnotations;
using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.DTOs;

public class UpdateServiceRequestDto : IValidatableObject
{
    private const int TitleMaxLength = 150;
    private const int DescriptionMaxLength = 2000;
    private const int DepartmentMaxLength = 100;
    private const int ResolutionNotesMaxLength = 2000;

    [StringLength(TitleMaxLength)]
    public string? Title { get; set; }

    [StringLength(DescriptionMaxLength)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "RequestCategoryId must be a valid category id.")]
    public int? RequestCategoryId { get; set; }

    public RequestStatus? Status { get; set; }

    public RequestPriority? Priority { get; set; }

    [StringLength(DepartmentMaxLength)]
    public string? AssignedDepartment { get; set; }

    [StringLength(ResolutionNotesMaxLength)]
    public string? ResolutionNotes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Title is not null && string.IsNullOrWhiteSpace(Title))
        {
            yield return new ValidationResult("Title cannot be blank when provided.", [nameof(Title)]);
        }

        if (Description is not null && string.IsNullOrWhiteSpace(Description))
        {
            yield return new ValidationResult("Description cannot be blank when provided.", [nameof(Description)]);
        }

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
