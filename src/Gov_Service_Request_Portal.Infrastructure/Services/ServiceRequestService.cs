using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using Gov_Service_Request_Portal.Core.DTOs;
using Gov_Service_Request_Portal.Core.Entities;
using Gov_Service_Request_Portal.Core.Enums;
using Gov_Service_Request_Portal.Core.Common;
using Gov_Service_Request_Portal.Core.Interfaces;
using Gov_Service_Request_Portal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gov_Service_Request_Portal.Infrastructure.Services;

public class ServiceRequestService(GovServiceDbContext dbContext) : IServiceRequestService
{
    public async Task<IReadOnlyCollection<ServiceRequestDto>> GetRequestsAsync(
        ServiceRequestQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        IQueryable<ServiceRequest> requests = dbContext.ServiceRequests
            .AsNoTracking()
            .Include(request => request.Citizen)
            .Include(request => request.Category)
            .Include(request => request.AgencyNotes);

        if (query.Status.HasValue)
        {
            requests = requests.Where(request => request.Status == query.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            requests = requests.Where(request => request.Category != null && request.Category.Name == query.Category);
        }

        if (query.Priority.HasValue)
        {
            requests = requests.Where(request => request.Priority == query.Priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Department))
        {
            requests = requests.Where(request => request.AssignedDepartment == query.Department);
        }

        var results = await requests
            .OrderByDescending(request => request.CreatedAt)
            .ToListAsync(cancellationToken);

        return results.Select(MapToDto).ToList();
    }

    public async Task<ServiceRequestDto?> GetRequestByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var request = await dbContext.ServiceRequests
            .AsNoTracking()
            .Include(serviceRequest => serviceRequest.Citizen)
            .Include(serviceRequest => serviceRequest.Category)
            .Include(serviceRequest => serviceRequest.AgencyNotes)
            .FirstOrDefaultAsync(serviceRequest => serviceRequest.Id == id, cancellationToken);

        return request is null ? null : MapToDto(request);
    }

    public async Task<ServiceResult<ServiceRequestDto>> CreateRequestAsync(
        CreateServiceRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateDto(request);
        if (validationError is not null)
        {
            return ServiceResult<ServiceRequestDto>.Failure(OperationErrorType.Validation, validationError);
        }

        var categoryExists = await dbContext.RequestCategories.AnyAsync(category => category.Id == request.RequestCategoryId, cancellationToken);

        if (!categoryExists)
        {
            return ServiceResult<ServiceRequestDto>.Failure(
                OperationErrorType.Validation,
                "RequestCategoryId does not match an existing category.");
        }

        var citizenResult = await GetOrCreateCitizenAsync(request, cancellationToken);
        if (!citizenResult.IsSuccess)
        {
            return ServiceResult<ServiceRequestDto>.Failure(
                citizenResult.ErrorType ?? OperationErrorType.Validation,
                citizenResult.ErrorMessage ?? "Citizen contact information is invalid.");
        }

        var now = DateTime.UtcNow;
        var entity = new ServiceRequest
        {
            CitizenId = citizenResult.Value!.Id,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            RequestCategoryId = request.RequestCategoryId,
            Status = RequestStatus.Submitted,
            Priority = request.Priority,
            AssignedDepartment = request.AssignedDepartment?.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.ServiceRequests.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);

        var createdRequest = await GetRequestByIdAsync(entity.Id, cancellationToken)
            ?? throw new InvalidOperationException("Created request could not be loaded.");

        return ServiceResult<ServiceRequestDto>.Success(createdRequest);
    }

    public async Task<ServiceResult<ServiceRequestDto>> UpdateRequestAsync(
        int id,
        UpdateServiceRequestDto request,
        string? userRole,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateDto(request);
        if (validationError is not null)
        {
            return ServiceResult<ServiceRequestDto>.Failure(OperationErrorType.Validation, validationError);
        }

        var entity = await dbContext.ServiceRequests.FirstOrDefaultAsync(serviceRequest => serviceRequest.Id == id, cancellationToken);

        if (entity is null)
        {
            return ServiceResult<ServiceRequestDto>.Failure(OperationErrorType.NotFound, "Service request was not found.");
        }

        if (request.RequestCategoryId.HasValue)
        {
            var categoryExists = await dbContext.RequestCategories
                .AnyAsync(category => category.Id == request.RequestCategoryId.Value, cancellationToken);

            if (!categoryExists)
            {
                return ServiceResult<ServiceRequestDto>.Failure(
                    OperationErrorType.Validation,
                    "RequestCategoryId does not match an existing category.");
            }
        }

        if (request.Status.HasValue)
        {
            validationError = ApplyStatusTransition(entity, request.Status.Value, request.ResolutionNotes, userRole);
            if (validationError is not null)
            {
                return StatusTransitionFailure(validationError);
            }
        }

        if (request.RequestCategoryId.HasValue)
        {
            entity.RequestCategoryId = request.RequestCategoryId.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.Title))
        {
            entity.Title = request.Title.Trim();
        }

        if (!string.IsNullOrWhiteSpace(request.Description))
        {
            entity.Description = request.Description.Trim();
        }

        if (request.Priority.HasValue)
        {
            entity.Priority = request.Priority.Value;
        }

        if (request.AssignedDepartment is not null)
        {
            entity.AssignedDepartment = string.IsNullOrWhiteSpace(request.AssignedDepartment)
                ? null
                : request.AssignedDepartment.Trim();
        }

        if (request.ResolutionNotes is not null)
        {
            entity.ResolutionNotes = string.IsNullOrWhiteSpace(request.ResolutionNotes)
                ? null
                : request.ResolutionNotes.Trim();
        }

        entity.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        var updatedRequest = await GetRequestByIdAsync(entity.Id, cancellationToken)
            ?? throw new InvalidOperationException("Updated request could not be loaded.");

        return ServiceResult<ServiceRequestDto>.Success(updatedRequest);
    }

    public async Task<ServiceResult<ServiceRequestDto>> UpdateRequestStatusAsync(
        int id,
        UpdateRequestStatusDto request,
        string? userRole,
        CancellationToken cancellationToken = default)
    {
        var validationError = ValidateDto(request);
        if (validationError is not null)
        {
            return ServiceResult<ServiceRequestDto>.Failure(OperationErrorType.Validation, validationError);
        }

        var entity = await dbContext.ServiceRequests.FirstOrDefaultAsync(serviceRequest => serviceRequest.Id == id, cancellationToken);

        if (entity is null)
        {
            return ServiceResult<ServiceRequestDto>.Failure(OperationErrorType.NotFound, "Service request was not found.");
        }

        validationError = ApplyStatusTransition(entity, request.Status, request.ResolutionNotes, userRole);
        if (validationError is not null)
        {
            return StatusTransitionFailure(validationError);
        }

        if (request.ResolutionNotes is not null)
        {
            entity.ResolutionNotes = string.IsNullOrWhiteSpace(request.ResolutionNotes)
                ? null
                : request.ResolutionNotes.Trim();
        }

        entity.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        var updatedRequest = await GetRequestByIdAsync(entity.Id, cancellationToken)
            ?? throw new InvalidOperationException("Updated request could not be loaded.");

        return ServiceResult<ServiceRequestDto>.Success(updatedRequest);
    }

    public async Task<bool> DeleteRequestAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.ServiceRequests.FirstOrDefaultAsync(request => request.Id == id, cancellationToken);

        if (entity is null)
        {
            return false;
        }

        dbContext.ServiceRequests.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ServiceRequestDto MapToDto(ServiceRequest request)
    {
        var citizenName = request.Citizen is null
            ? string.Empty
            : $"{request.Citizen.FirstName} {request.Citizen.LastName}";

        return new ServiceRequestDto(
            request.Id,
            request.CitizenId,
            citizenName,
            request.Title,
            request.Description,
            request.RequestCategoryId,
            request.Category?.Name ?? string.Empty,
            request.Status,
            request.Priority,
            request.CreatedAt,
            request.UpdatedAt,
            request.AssignedDepartment,
            request.ResolutionNotes,
            request.AgencyNotes
                .OrderByDescending(note => note.CreatedAt)
                .Select(note => new AgencyNoteDto(note.Id, note.ServiceRequestId, note.NoteText, note.CreatedBy, note.CreatedAt))
                .ToList());
    }

    private static string? ValidateDto(object dto)
    {
        var validationResults = new List<ValidationResult>();
        var context = new ValidationContext(dto);

        return Validator.TryValidateObject(dto, context, validationResults, true)
            ? null
            : string.Join(" ", validationResults.Select(result => result.ErrorMessage));
    }

    private static string? ValidateCitizenContact(Citizen citizen)
    {
        if (!MailAddress.TryCreate(citizen.Email, out _))
        {
            return "Citizen email address is invalid.";
        }

        if (!string.IsNullOrWhiteSpace(citizen.PhoneNumber))
        {
            var digitCount = citizen.PhoneNumber.Count(char.IsDigit);
            if (digitCount < 7)
            {
                return "Citizen phone number is invalid.";
            }
        }

        return null;
    }

    private async Task<ServiceResult<Citizen>> GetOrCreateCitizenAsync(
        CreateServiceRequestDto request,
        CancellationToken cancellationToken)
    {
        if (request.CitizenId.HasValue)
        {
            var existingCitizen = await dbContext.Citizens
                .FirstOrDefaultAsync(citizen => citizen.Id == request.CitizenId.Value, cancellationToken);

            if (existingCitizen is null)
            {
                return ServiceResult<Citizen>.Failure(
                    OperationErrorType.Validation,
                    "CitizenId does not match an existing citizen.");
            }

            var existingValidationError = ValidateCitizenContact(existingCitizen);
            return existingValidationError is null
                ? ServiceResult<Citizen>.Success(existingCitizen)
                : ServiceResult<Citizen>.Failure(OperationErrorType.Validation, existingValidationError);
        }

        var citizen = new Citizen
        {
            FirstName = request.CitizenFirstName!.Trim(),
            LastName = request.CitizenLastName!.Trim(),
            Email = request.CitizenEmail!.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.CitizenPhoneNumber)
                ? null
                : request.CitizenPhoneNumber.Trim(),
            MailingAddress = string.IsNullOrWhiteSpace(request.CitizenMailingAddress)
                ? null
                : request.CitizenMailingAddress.Trim()
        };

        var validationError = ValidateCitizenContact(citizen);
        if (validationError is not null)
        {
            return ServiceResult<Citizen>.Failure(OperationErrorType.Validation, validationError);
        }

        dbContext.Citizens.Add(citizen);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ServiceResult<Citizen>.Success(citizen);
    }

    private static string? ApplyStatusTransition(
        ServiceRequest request,
        RequestStatus newStatus,
        string? resolutionNotes,
        string? userRole)
    {
        if (!Enum.IsDefined(newStatus))
        {
            return "Status must be a valid request status.";
        }

        if (request.Status == newStatus)
        {
            return null;
        }

        if (RequiresStaff(newStatus) && !IsStaff(userRole))
        {
            return "Only staff can move requests to InReview, Resolved, or Rejected.";
        }

        if (newStatus == RequestStatus.Resolved && string.IsNullOrWhiteSpace(resolutionNotes))
        {
            return "Resolved requests require resolution notes.";
        }

        if (!IsValidTransition(request.Status, newStatus))
        {
            return $"Invalid status transition from {request.Status} to {newStatus}.";
        }

        request.Status = newStatus;
        return null;
    }

    private static ServiceResult<ServiceRequestDto> StatusTransitionFailure(string message)
    {
        var errorType = message.StartsWith("Only staff", StringComparison.OrdinalIgnoreCase)
            ? OperationErrorType.Forbidden
            : OperationErrorType.Validation;

        return ServiceResult<ServiceRequestDto>.Failure(errorType, message);
    }

    private static bool RequiresStaff(RequestStatus status)
    {
        return status is RequestStatus.InReview or RequestStatus.Resolved or RequestStatus.Rejected;
    }

    private static bool IsStaff(string? userRole)
    {
        return string.Equals(userRole, "Staff", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsValidTransition(RequestStatus currentStatus, RequestStatus newStatus)
    {
        return currentStatus switch
        {
            RequestStatus.Submitted => newStatus is RequestStatus.InReview or RequestStatus.Rejected,
            RequestStatus.InReview => newStatus is RequestStatus.Resolved or RequestStatus.Rejected,
            RequestStatus.Resolved => false,
            RequestStatus.Rejected => false,
            _ => false
        };
    }
}
