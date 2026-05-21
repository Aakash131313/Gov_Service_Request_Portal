using Gov_Service_Request_Portal.Core.Common;
using Gov_Service_Request_Portal.Core.DTOs;
using Gov_Service_Request_Portal.Core.Entities;
using Gov_Service_Request_Portal.Core.Enums;
using Gov_Service_Request_Portal.Infrastructure.Data;
using Gov_Service_Request_Portal.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Gov_Service_Request_Portal.Tests;

public class ServiceRequestServiceTests
{
    [Fact]
    public async Task CreateRequestAsync_WithValidRequest_CreatesSubmittedRequest()
    {
        await using var database = await TestDatabase.CreateAsync();
        var service = new ServiceRequestService(database.Context);

        var result = await service.CreateRequestAsync(new CreateServiceRequestDto
        {
            CitizenId = database.CitizenId,
            RequestCategoryId = database.PublicWorksCategoryId,
            Title = "Pothole repair",
            Description = "There is a large pothole near the community center.",
            Priority = RequestPriority.High,
            AssignedDepartment = "PublicWorks"
        });

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(RequestStatus.Submitted, result.Value.Status);
        Assert.Equal("Pothole repair", result.Value.Title);
    }

    [Fact]
    public async Task CreateRequestAsync_WithCitizenContact_CreatesRequestForSubmittedCitizen()
    {
        await using var database = await TestDatabase.CreateAsync();
        var service = new ServiceRequestService(database.Context);

        var result = await service.CreateRequestAsync(new CreateServiceRequestDto
        {
            CitizenFirstName = "Morgan",
            CitizenLastName = "Lee",
            CitizenEmail = "morgan.lee@example.com",
            CitizenPhoneNumber = "555-0140",
            CitizenMailingAddress = "140 Demo Plaza",
            RequestCategoryId = database.PublicWorksCategoryId,
            Title = "Tree trimming request",
            Description = "Branches are blocking the sidewalk in a demo scenario.",
            Priority = RequestPriority.Medium,
            AssignedDepartment = "PublicWorks"
        });

        Assert.True(result.IsSuccess);
        Assert.Equal("Morgan Lee", result.Value!.CitizenName);
        Assert.NotEqual(database.CitizenId, result.Value.CitizenId);
    }

    [Fact]
    public async Task CreateRequestAsync_WithInvalidInput_ReturnsValidationFailure()
    {
        await using var database = await TestDatabase.CreateAsync();
        var service = new ServiceRequestService(database.Context);

        var result = await service.CreateRequestAsync(new CreateServiceRequestDto
        {
            CitizenId = database.CitizenId,
            RequestCategoryId = database.PublicWorksCategoryId,
            Title = " ",
            Description = "Missing a meaningful title.",
            Priority = RequestPriority.High
        });

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorType.Validation, result.ErrorType);
        Assert.Contains("Title", result.ErrorMessage);
    }

    [Fact]
    public async Task UpdateRequestStatusAsync_WhenUserIsNotStaff_ReturnsForbidden()
    {
        await using var database = await TestDatabase.CreateAsync();
        var requestId = await database.AddRequestAsync(RequestStatus.Submitted, RequestPriority.Medium, "PublicWorks");
        var service = new ServiceRequestService(database.Context);

        var result = await service.UpdateRequestStatusAsync(
            requestId,
            new UpdateRequestStatusDto { Status = RequestStatus.InReview },
            userRole: null);

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorType.Forbidden, result.ErrorType);
    }

    [Fact]
    public async Task UpdateRequestStatusAsync_WhenUserIsStaff_AllowsStatusUpdate()
    {
        await using var database = await TestDatabase.CreateAsync();
        var requestId = await database.AddRequestAsync(RequestStatus.Submitted, RequestPriority.Medium, "PublicWorks");
        var service = new ServiceRequestService(database.Context);

        var result = await service.UpdateRequestStatusAsync(
            requestId,
            new UpdateRequestStatusDto { Status = RequestStatus.InReview },
            userRole: "Staff");

        Assert.True(result.IsSuccess);
        Assert.Equal(RequestStatus.InReview, result.Value!.Status);
    }

    [Fact]
    public async Task UpdateRequestStatusAsync_WhenResolvedWithoutResolutionNotes_ReturnsValidationFailure()
    {
        await using var database = await TestDatabase.CreateAsync();
        var requestId = await database.AddRequestAsync(RequestStatus.InReview, RequestPriority.High, "PublicWorks");
        var service = new ServiceRequestService(database.Context);

        var result = await service.UpdateRequestStatusAsync(
            requestId,
            new UpdateRequestStatusDto { Status = RequestStatus.Resolved },
            userRole: "Staff");

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorType.Validation, result.ErrorType);
        Assert.Contains("resolution notes", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpdateRequestStatusAsync_WithInvalidTransition_ReturnsValidationFailure()
    {
        await using var database = await TestDatabase.CreateAsync();
        var requestId = await database.AddRequestAsync(RequestStatus.Submitted, RequestPriority.High, "PublicWorks");
        var service = new ServiceRequestService(database.Context);

        var result = await service.UpdateRequestStatusAsync(
            requestId,
            new UpdateRequestStatusDto
            {
                Status = RequestStatus.Resolved,
                ResolutionNotes = "Closing directly from submitted should not be allowed."
            },
            userRole: "Staff");

        Assert.False(result.IsSuccess);
        Assert.Equal(OperationErrorType.Validation, result.ErrorType);
        Assert.Contains("Invalid status transition", result.ErrorMessage);
    }

    [Fact]
    public async Task GetRequestsAsync_FiltersByStatusCategoryPriorityAndDepartment()
    {
        await using var database = await TestDatabase.CreateAsync();
        await database.AddRequestAsync(RequestStatus.Submitted, RequestPriority.High, "PublicWorks", database.PublicWorksCategoryId);
        await database.AddRequestAsync(RequestStatus.InReview, RequestPriority.Low, "MotorVehicles", database.MotorVehiclesCategoryId);
        await database.AddRequestAsync(RequestStatus.Submitted, RequestPriority.Low, "PublicWorks", database.PublicWorksCategoryId);

        var service = new ServiceRequestService(database.Context);

        var results = await service.GetRequestsAsync(new ServiceRequestQueryParameters
        {
            Status = RequestStatus.Submitted,
            Category = "TestPublicWorks",
            Priority = RequestPriority.High,
            Department = "PublicWorks"
        });

        var request = Assert.Single(results);
        Assert.Equal(RequestStatus.Submitted, request.Status);
        Assert.Equal("TestPublicWorks", request.Category);
        Assert.Equal(RequestPriority.High, request.Priority);
        Assert.Equal("PublicWorks", request.AssignedDepartment);
    }

    [Fact]
    public async Task UpdateRequestAsync_WhenRequestChanges_UpdatesUpdatedAt()
    {
        await using var database = await TestDatabase.CreateAsync();
        var requestId = await database.AddRequestAsync(RequestStatus.Submitted, RequestPriority.Medium, "PublicWorks");
        var original = await database.Context.ServiceRequests.AsNoTracking().SingleAsync(request => request.Id == requestId);

        var service = new ServiceRequestService(database.Context);
        var result = await service.UpdateRequestAsync(
            requestId,
            new UpdateServiceRequestDto { Title = "Updated request title" },
            userRole: null);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value!.UpdatedAt > original.UpdatedAt);
        Assert.Equal("Updated request title", result.Value.Title);
    }

    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly string _databasePath;

        private TestDatabase(string databasePath, GovServiceDbContext context)
        {
            _databasePath = databasePath;
            Context = context;
        }

        public GovServiceDbContext Context { get; }

        public int CitizenId { get; private set; }

        public int PublicWorksCategoryId { get; private set; }

        public int MotorVehiclesCategoryId { get; private set; }

        public static async Task<TestDatabase> CreateAsync()
        {
            var databasePath = Path.Combine(Path.GetTempPath(), $"gov-service-portal-{Guid.NewGuid():N}.db");
            var options = new DbContextOptionsBuilder<GovServiceDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;

            var context = new GovServiceDbContext(options);
            await context.Database.EnsureCreatedAsync();

            var database = new TestDatabase(databasePath, context);
            await database.SeedAsync();

            return database;
        }

        public async Task<int> AddRequestAsync(
            RequestStatus status,
            RequestPriority priority,
            string department,
            int? categoryId = null)
        {
            var createdAt = DateTime.UtcNow.AddDays(-2);
            var request = new ServiceRequest
            {
                CitizenId = CitizenId,
                RequestCategoryId = categoryId ?? PublicWorksCategoryId,
                Title = $"{department} request",
                Description = "Sample service request for workflow testing.",
                Status = status,
                Priority = priority,
                AssignedDepartment = department,
                CreatedAt = createdAt,
                UpdatedAt = createdAt
            };

            Context.ServiceRequests.Add(request);
            await Context.SaveChangesAsync();

            return request.Id;
        }

        public async ValueTask DisposeAsync()
        {
            await Context.Database.EnsureDeletedAsync();
            await Context.DisposeAsync();

            try
            {
                if (File.Exists(_databasePath))
                {
                    File.Delete(_databasePath);
                }
            }
            catch (IOException)
            {
                // SQLite can release file handles slightly after context disposal on Windows.
            }
        }

        private async Task SeedAsync()
        {
            var citizen = new Citizen
            {
                FirstName = "Jordan",
                LastName = "Rivera",
                Email = "jordan.rivera@example.com",
                PhoneNumber = "555-0100",
                MailingAddress = "100 Main Street"
            };

            var publicWorks = new RequestCategory
            {
                Name = "TestPublicWorks",
                Description = "Roads, utilities, and public infrastructure"
            };

            var motorVehicles = new RequestCategory
            {
                Name = "TestMotorVehicles",
                Description = "Vehicle registration and records"
            };

            Context.Citizens.Add(citizen);
            Context.RequestCategories.AddRange(publicWorks, motorVehicles);
            await Context.SaveChangesAsync();

            CitizenId = citizen.Id;
            PublicWorksCategoryId = publicWorks.Id;
            MotorVehiclesCategoryId = motorVehicles.Id;
        }
    }
}
