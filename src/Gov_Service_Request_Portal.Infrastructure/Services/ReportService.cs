using Gov_Service_Request_Portal.Core.DTOs;
using Gov_Service_Request_Portal.Core.Enums;
using Gov_Service_Request_Portal.Core.Interfaces;
using Gov_Service_Request_Portal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gov_Service_Request_Portal.Infrastructure.Services;

public class ReportService(GovServiceDbContext dbContext) : IReportService
{
    public async Task<SummaryReportDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalRequests = await dbContext.ServiceRequests.CountAsync(cancellationToken);
        var openRequests = await dbContext.ServiceRequests
            .CountAsync(request => request.Status != RequestStatus.Resolved && request.Status != RequestStatus.Rejected, cancellationToken);
        var resolvedRequests = await dbContext.ServiceRequests
            .CountAsync(request => request.Status == RequestStatus.Resolved, cancellationToken);

        var categoryGroups = await dbContext.ServiceRequests
            .AsNoTracking()
            .GroupBy(request => request.Category!.Name)
            .Select(group => new { Name = group.Key, Count = group.Count() })
            .OrderBy(group => group.Name)
            .ToListAsync(cancellationToken);

        var statusGroups = await dbContext.ServiceRequests
            .AsNoTracking()
            .GroupBy(request => request.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .OrderBy(group => group.Status)
            .ToListAsync(cancellationToken);

        var requestDurations = await dbContext.ServiceRequests
            .AsNoTracking()
            .Select(request => new
            {
                request.CreatedAt,
                request.UpdatedAt,
                request.Status
            })
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        var averageDaysOpen = requestDurations.Count == 0
            ? 0
            : requestDurations
                .Average(request =>
                {
                    var endDate = request.Status is RequestStatus.Resolved or RequestStatus.Rejected
                        ? request.UpdatedAt
                        : now;

                    return (endDate - request.CreatedAt).TotalDays;
                });

        return new SummaryReportDto(
            totalRequests,
            openRequests,
            resolvedRequests,
            Math.Round(averageDaysOpen, 2),
            categoryGroups.Select(group => new ReportGroupDto(group.Name, group.Count)).ToList(),
            statusGroups.Select(group => new ReportGroupDto(group.Status.ToString(), group.Count)).ToList());
    }
}
