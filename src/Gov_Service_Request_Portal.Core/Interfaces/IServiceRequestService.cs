using Gov_Service_Request_Portal.Core.Common;
using Gov_Service_Request_Portal.Core.DTOs;

namespace Gov_Service_Request_Portal.Core.Interfaces;

public interface IServiceRequestService
{
    Task<IReadOnlyCollection<ServiceRequestDto>> GetRequestsAsync(ServiceRequestQueryParameters query, CancellationToken cancellationToken = default);

    Task<ServiceRequestDto?> GetRequestByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ServiceResult<ServiceRequestDto>> CreateRequestAsync(CreateServiceRequestDto request, CancellationToken cancellationToken = default);

    Task<ServiceResult<ServiceRequestDto>> UpdateRequestAsync(int id, UpdateServiceRequestDto request, string? userRole, CancellationToken cancellationToken = default);

    Task<ServiceResult<ServiceRequestDto>> UpdateRequestStatusAsync(int id, UpdateRequestStatusDto request, string? userRole, CancellationToken cancellationToken = default);

    Task<bool> DeleteRequestAsync(int id, CancellationToken cancellationToken = default);
}
