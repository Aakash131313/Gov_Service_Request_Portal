using Gov_Service_Request_Portal.Core.DTOs;

namespace Gov_Service_Request_Portal.Core.Interfaces;

public interface IReportService
{
    Task<SummaryReportDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
