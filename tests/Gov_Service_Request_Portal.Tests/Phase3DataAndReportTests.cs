using Gov_Service_Request_Portal.Api.Controllers;
using Gov_Service_Request_Portal.Core.DTOs;
using Gov_Service_Request_Portal.Core.Enums;
using Gov_Service_Request_Portal.Infrastructure.Data;
using Gov_Service_Request_Portal.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Gov_Service_Request_Portal.Tests;

public class Phase3DataAndReportTests
{
    [Fact]
    public async Task DatabaseSeedData_CanLoadThroughMigration()
    {
        await using var database = await SeededDatabase.CreateAsync();

        Assert.Equal(5, await database.Context.Citizens.CountAsync());
        Assert.Equal(5, await database.Context.RequestCategories.CountAsync());
        Assert.Equal(15, await database.Context.ServiceRequests.CountAsync());
        Assert.True(await database.Context.AgencyNotes.CountAsync() >= 5);
    }

    [Fact]
    public async Task GetRequestsAsync_WithCombinedFilters_ReturnsMatchingSeedData()
    {
        await using var database = await SeededDatabase.CreateAsync();
        var service = new ServiceRequestService(database.Context);

        var results = await service.GetRequestsAsync(new ServiceRequestQueryParameters
        {
            Status = RequestStatus.Submitted,
            Category = "Permits",
            Priority = RequestPriority.High,
            Department = "Permits"
        });

        var request = Assert.Single(results);
        Assert.Equal("Permit application help", request.Title);
    }

    [Fact]
    public async Task ReportsController_GetSummary_ReturnsTotalRequestCount()
    {
        await using var database = await SeededDatabase.CreateAsync();
        var controller = new ReportsController(new ReportService(database.Context));

        var result = await controller.GetSummary(CancellationToken.None);

        var summary = AssertOkSummary(result);
        Assert.Equal(15, summary.TotalRequests);
    }

    [Fact]
    public async Task ReportService_GetSummary_GroupsRequestsByCategory()
    {
        await using var database = await SeededDatabase.CreateAsync();
        var service = new ReportService(database.Context);

        var summary = await service.GetSummaryAsync();

        Assert.Equal(3, summary.RequestsByCategory.Single(group => group.Name == "PublicWorks").Count);
        Assert.Equal(3, summary.RequestsByCategory.Single(group => group.Name == "MotorVehicles").Count);
        Assert.Equal(3, summary.RequestsByCategory.Single(group => group.Name == "Permits").Count);
        Assert.Equal(3, summary.RequestsByCategory.Single(group => group.Name == "BenefitsSupport").Count);
        Assert.Equal(3, summary.RequestsByCategory.Single(group => group.Name == "AddressChange").Count);
    }

    [Fact]
    public async Task ReportService_GetSummary_GroupsRequestsByStatus()
    {
        await using var database = await SeededDatabase.CreateAsync();
        var service = new ReportService(database.Context);

        var summary = await service.GetSummaryAsync();

        Assert.Equal(5, summary.RequestsByStatus.Single(group => group.Name == "Submitted").Count);
        Assert.Equal(4, summary.RequestsByStatus.Single(group => group.Name == "InReview").Count);
        Assert.Equal(4, summary.RequestsByStatus.Single(group => group.Name == "Resolved").Count);
        Assert.Equal(2, summary.RequestsByStatus.Single(group => group.Name == "Rejected").Count);
    }

    [Fact]
    public async Task ReportService_GetSummary_CalculatesOpenRequestCount()
    {
        await using var database = await SeededDatabase.CreateAsync();
        var service = new ReportService(database.Context);

        var summary = await service.GetSummaryAsync();

        Assert.Equal(9, summary.OpenRequests);
    }

    [Fact]
    public async Task ReportService_GetSummary_CalculatesResolvedRequestCount()
    {
        await using var database = await SeededDatabase.CreateAsync();
        var service = new ReportService(database.Context);

        var summary = await service.GetSummaryAsync();

        Assert.Equal(4, summary.ResolvedRequests);
    }

    private static SummaryReportDto AssertOkSummary(ActionResult<SummaryReportDto> result)
    {
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        return Assert.IsType<SummaryReportDto>(okResult.Value);
    }

    private sealed class SeededDatabase : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;

        private SeededDatabase(SqliteConnection connection, GovServiceDbContext context)
        {
            _connection = connection;
            Context = context;
        }

        public GovServiceDbContext Context { get; }

        public static async Task<SeededDatabase> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<GovServiceDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new GovServiceDbContext(options);
            await context.Database.MigrateAsync();

            return new SeededDatabase(connection, context);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
