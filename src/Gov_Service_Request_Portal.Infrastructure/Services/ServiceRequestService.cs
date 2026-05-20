using Gov_Service_Request_Portal.Core.DTOs;
using Gov_Service_Request_Portal.Core.Entities;
using Gov_Service_Request_Portal.Core.Enums;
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

    public async Task<ServiceRequestDto> CreateRequestAsync(
        CreateServiceRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var citizenExists = await dbContext.Citizens.AnyAsync(citizen => citizen.Id == request.CitizenId, cancellationToken);
        var categoryExists = await dbContext.RequestCategories.AnyAsync(category => category.Id == request.RequestCategoryId, cancellationToken);

        if (!citizenExists)
        {
            throw new ArgumentException("CitizenId does not match an existing citizen.", nameof(request));
        }

        if (!categoryExists)
        {
            throw new ArgumentException("RequestCategoryId does not match an existing category.", nameof(request));
        }

        var now = DateTime.UtcNow;
        var entity = new ServiceRequest
        {
            CitizenId = request.CitizenId,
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

        return await GetRequestByIdAsync(entity.Id, cancellationToken)
            ?? throw new InvalidOperationException("Created request could not be loaded.");
    }

    public async Task<ServiceRequestDto?> UpdateRequestAsync(
        int id,
        UpdateServiceRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.ServiceRequests.FirstOrDefaultAsync(serviceRequest => serviceRequest.Id == id, cancellationToken);

        if (entity is null)
        {
            return null;
        }

        if (request.RequestCategoryId.HasValue)
        {
            var categoryExists = await dbContext.RequestCategories
                .AnyAsync(category => category.Id == request.RequestCategoryId.Value, cancellationToken);

            if (!categoryExists)
            {
                throw new ArgumentException("RequestCategoryId does not match an existing category.", nameof(request));
            }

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

        if (request.Status.HasValue)
        {
            entity.Status = request.Status.Value;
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

        return await GetRequestByIdAsync(entity.Id, cancellationToken);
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
}
