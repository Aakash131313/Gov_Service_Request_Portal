namespace Gov_Service_Request_Portal.Core.DTOs;

public record SummaryReportDto(
    int TotalRequests,
    int OpenRequests,
    int ResolvedRequests,
    double AverageDaysOpen,
    IReadOnlyCollection<ReportGroupDto> RequestsByCategory,
    IReadOnlyCollection<ReportGroupDto> RequestsByStatus);
