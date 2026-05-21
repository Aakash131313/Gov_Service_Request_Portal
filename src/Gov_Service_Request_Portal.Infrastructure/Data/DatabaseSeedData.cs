using Gov_Service_Request_Portal.Core.Entities;
using Gov_Service_Request_Portal.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Gov_Service_Request_Portal.Infrastructure.Data;

public static class DatabaseSeedData
{
    private static readonly DateTime BaseDate = new(2026, 5, 20, 9, 0, 0, DateTimeKind.Utc);

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Citizen>().HasData(
            new Citizen
            {
                Id = 1,
                FirstName = "Alex",
                LastName = "Morgan",
                Email = "alex.morgan@example.com",
                PhoneNumber = "555-0101",
                MailingAddress = "101 Demo Lane"
            },
            new Citizen
            {
                Id = 2,
                FirstName = "Taylor",
                LastName = "Chen",
                Email = "taylor.chen@example.com",
                PhoneNumber = "555-0102",
                MailingAddress = "202 Sample Street"
            },
            new Citizen
            {
                Id = 3,
                FirstName = "Jordan",
                LastName = "Patel",
                Email = "jordan.patel@example.com",
                PhoneNumber = "555-0103",
                MailingAddress = "303 Mockingbird Court"
            },
            new Citizen
            {
                Id = 4,
                FirstName = "Casey",
                LastName = "Rivera",
                Email = "casey.rivera@example.com",
                PhoneNumber = "555-0104",
                MailingAddress = "404 Example Avenue"
            },
            new Citizen
            {
                Id = 5,
                FirstName = "Riley",
                LastName = "Johnson",
                Email = "riley.johnson@example.com",
                PhoneNumber = "555-0105",
                MailingAddress = "505 Training Boulevard"
            });

        modelBuilder.Entity<RequestCategory>().HasData(
            new RequestCategory { Id = 1, Name = "PublicWorks", Description = "Demo requests for streets, sidewalks, and public infrastructure." },
            new RequestCategory { Id = 2, Name = "MotorVehicles", Description = "Demo requests for vehicle registration and records questions." },
            new RequestCategory { Id = 3, Name = "Permits", Description = "Demo requests for permit questions and application support." },
            new RequestCategory { Id = 4, Name = "BenefitsSupport", Description = "Demo requests for benefits program support." },
            new RequestCategory { Id = 5, Name = "AddressChange", Description = "Demo requests for address updates and record corrections." });

        modelBuilder.Entity<ServiceRequest>().HasData(
            BuildRequest(1, 1, 1, "Sidewalk repair request", "Demo request for a cracked sidewalk near a community walkway.", RequestStatus.Submitted, RequestPriority.High, "PublicWorks", 0, null),
            BuildRequest(2, 2, 2, "Vehicle registration question", "Demo request asking about renewal document requirements.", RequestStatus.InReview, RequestPriority.Medium, "MotorVehicles", -1, null),
            BuildRequest(3, 3, 3, "Permit status inquiry", "Demo request checking the status of a residential permit.", RequestStatus.Resolved, RequestPriority.Medium, "Permits", -2, "Permit status was provided to the citizen."),
            BuildRequest(4, 4, 4, "Benefits appointment support", "Demo request for help scheduling a benefits support appointment.", RequestStatus.Submitted, RequestPriority.Low, "BenefitsSupport", -3, null),
            BuildRequest(5, 5, 5, "Mailing address correction", "Demo request to correct a mailing address in records.", RequestStatus.Rejected, RequestPriority.Low, "AddressChange", -4, "Request was rejected because required verification was missing."),
            BuildRequest(6, 1, 2, "Registration fee clarification", "Demo request asking for clarification about a registration fee.", RequestStatus.Submitted, RequestPriority.Medium, "MotorVehicles", -5, null),
            BuildRequest(7, 2, 1, "Streetlight outage", "Demo request reporting a streetlight outage on a sample block.", RequestStatus.InReview, RequestPriority.High, "PublicWorks", -6, null),
            BuildRequest(8, 3, 4, "Benefit document upload help", "Demo request for help with benefit document upload steps.", RequestStatus.Resolved, RequestPriority.High, "BenefitsSupport", -7, "Citizen received document upload instructions."),
            BuildRequest(9, 4, 3, "Permit inspection question", "Demo request asking about inspection scheduling.", RequestStatus.Submitted, RequestPriority.Medium, "Permits", -8, null),
            BuildRequest(10, 5, 5, "Address update confirmation", "Demo request asking whether an address update was processed.", RequestStatus.InReview, RequestPriority.Medium, "AddressChange", -9, null),
            BuildRequest(11, 1, 1, "Pothole repair", "Demo request reporting a pothole in a training scenario.", RequestStatus.Resolved, RequestPriority.Urgent, "PublicWorks", -10, "Repair work order was completed in the demo workflow."),
            BuildRequest(12, 2, 2, "Title record question", "Demo request asking about a vehicle title record.", RequestStatus.Rejected, RequestPriority.Medium, "MotorVehicles", -11, "Request was rejected because duplicate demo records were submitted."),
            BuildRequest(13, 3, 3, "Permit application help", "Demo request asking for help completing a permit application.", RequestStatus.Submitted, RequestPriority.High, "Permits", -12, null),
            BuildRequest(14, 4, 4, "Benefits eligibility question", "Demo request asking about eligibility review steps.", RequestStatus.InReview, RequestPriority.Medium, "BenefitsSupport", -13, null),
            BuildRequest(15, 5, 5, "Record address typo", "Demo request reporting a typo in an address record.", RequestStatus.Resolved, RequestPriority.Low, "AddressChange", -14, "Address record typo was corrected in the demo workflow."));

        modelBuilder.Entity<AgencyNote>().HasData(
            BuildNote(1, 2, "Initial staff review started for the demo vehicle request.", "Demo Staff", -1),
            BuildNote(2, 3, "Citizen was sent a demo permit status update.", "Demo Staff", -1),
            BuildNote(3, 7, "Demo public works team assigned the streetlight request.", "Demo Supervisor", -5),
            BuildNote(4, 8, "Document upload instructions were sent in the demo workflow.", "Demo Staff", -6),
            BuildNote(5, 10, "Address update request moved to staff review.", "Demo Staff", -8),
            BuildNote(6, 11, "Repair work order was marked complete in demo data.", "Demo Supervisor", -9),
            BuildNote(7, 14, "Eligibility question routed for demo staff review.", "Demo Staff", -12));
    }

    private static ServiceRequest BuildRequest(
        int id,
        int citizenId,
        int categoryId,
        string title,
        string description,
        RequestStatus status,
        RequestPriority priority,
        string department,
        int createdOffsetDays,
        string? resolutionNotes)
    {
        var createdAt = BaseDate.AddDays(createdOffsetDays);
        var updatedAt = status is RequestStatus.Resolved or RequestStatus.Rejected
            ? createdAt.AddDays(2)
            : createdAt.AddHours(6);

        return new ServiceRequest
        {
            Id = id,
            CitizenId = citizenId,
            RequestCategoryId = categoryId,
            Title = title,
            Description = description,
            Status = status,
            Priority = priority,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt,
            AssignedDepartment = department,
            ResolutionNotes = resolutionNotes
        };
    }

    private static AgencyNote BuildNote(int id, int serviceRequestId, string noteText, string createdBy, int createdOffsetDays)
    {
        return new AgencyNote
        {
            Id = id,
            ServiceRequestId = serviceRequestId,
            NoteText = noteText,
            CreatedBy = createdBy,
            CreatedAt = BaseDate.AddDays(createdOffsetDays).AddHours(1)
        };
    }
}
