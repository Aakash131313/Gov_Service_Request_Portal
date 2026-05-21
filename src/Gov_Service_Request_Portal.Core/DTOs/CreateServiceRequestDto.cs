using System.ComponentModel.DataAnnotations;
using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Core.DTOs;

public class CreateServiceRequestDto : IValidatableObject
{
    private const int NameMaxLength = 100;
    private const int EmailMaxLength = 254;
    private const int PhoneMaxLength = 30;
    private const int MailingAddressMaxLength = 300;
    private const int TitleMaxLength = 150;
    private const int DescriptionMaxLength = 2000;
    private const int DepartmentMaxLength = 100;

    [Range(1, int.MaxValue, ErrorMessage = "CitizenId is required.")]
    public int? CitizenId { get; set; }

    [StringLength(NameMaxLength)]
    public string? CitizenFirstName { get; set; }

    [StringLength(NameMaxLength)]
    public string? CitizenLastName { get; set; }

    [StringLength(EmailMaxLength)]
    public string? CitizenEmail { get; set; }

    [StringLength(PhoneMaxLength)]
    public string? CitizenPhoneNumber { get; set; }

    [StringLength(MailingAddressMaxLength)]
    public string? CitizenMailingAddress { get; set; }

    [Required]
    [StringLength(TitleMaxLength)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(DescriptionMaxLength)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "RequestCategoryId is required.")]
    public int RequestCategoryId { get; set; }

    [Required]
    public RequestPriority Priority { get; set; } = RequestPriority.Medium;

    [StringLength(DepartmentMaxLength)]
    public string? AssignedDepartment { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            yield return new ValidationResult("Title is required.", [nameof(Title)]);
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            yield return new ValidationResult("Description is required.", [nameof(Description)]);
        }

        if (!Enum.IsDefined(Priority))
        {
            yield return new ValidationResult("Priority must be a valid request priority.", [nameof(Priority)]);
        }

        if (!CitizenId.HasValue)
        {
            if (string.IsNullOrWhiteSpace(CitizenFirstName))
            {
                yield return new ValidationResult("Citizen first name is required when CitizenId is not provided.", [nameof(CitizenFirstName)]);
            }

            if (string.IsNullOrWhiteSpace(CitizenLastName))
            {
                yield return new ValidationResult("Citizen last name is required when CitizenId is not provided.", [nameof(CitizenLastName)]);
            }

            if (string.IsNullOrWhiteSpace(CitizenEmail))
            {
                yield return new ValidationResult("Citizen email is required when CitizenId is not provided.", [nameof(CitizenEmail)]);
            }
        }
    }
}
