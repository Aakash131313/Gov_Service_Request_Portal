using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Gov_Service_Request_Portal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Citizens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    MailingAddress = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citizens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CitizenId = table.Column<int>(type: "INTEGER", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    RequestCategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Priority = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AssignedDepartment = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    ResolutionNotes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceRequests_Citizens_CitizenId",
                        column: x => x.CitizenId,
                        principalTable: "Citizens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceRequests_RequestCategories_RequestCategoryId",
                        column: x => x.RequestCategoryId,
                        principalTable: "RequestCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AgencyNotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ServiceRequestId = table.Column<int>(type: "INTEGER", nullable: false),
                    NoteText = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgencyNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgencyNotes_ServiceRequests_ServiceRequestId",
                        column: x => x.ServiceRequestId,
                        principalTable: "ServiceRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Citizens",
                columns: new[] { "Id", "Email", "FirstName", "LastName", "MailingAddress", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "alex.morgan@example.com", "Alex", "Morgan", "101 Demo Lane", "555-0101" },
                    { 2, "taylor.chen@example.com", "Taylor", "Chen", "202 Sample Street", "555-0102" },
                    { 3, "jordan.patel@example.com", "Jordan", "Patel", "303 Mockingbird Court", "555-0103" },
                    { 4, "casey.rivera@example.com", "Casey", "Rivera", "404 Example Avenue", "555-0104" },
                    { 5, "riley.johnson@example.com", "Riley", "Johnson", "505 Training Boulevard", "555-0105" }
                });

            migrationBuilder.InsertData(
                table: "RequestCategories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Demo requests for streets, sidewalks, and public infrastructure.", "PublicWorks" },
                    { 2, "Demo requests for vehicle registration and records questions.", "MotorVehicles" },
                    { 3, "Demo requests for permit questions and application support.", "Permits" },
                    { 4, "Demo requests for benefits program support.", "BenefitsSupport" },
                    { 5, "Demo requests for address updates and record corrections.", "AddressChange" }
                });

            migrationBuilder.InsertData(
                table: "ServiceRequests",
                columns: new[] { "Id", "AssignedDepartment", "CitizenId", "CreatedAt", "Description", "Priority", "RequestCategoryId", "ResolutionNotes", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "PublicWorks", 1, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request for a cracked sidewalk near a community walkway.", "High", 1, null, "Submitted", "Sidewalk repair request", new DateTime(2026, 1, 15, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "MotorVehicles", 2, new DateTime(2026, 1, 14, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request asking about renewal document requirements.", "Medium", 2, null, "InReview", "Vehicle registration question", new DateTime(2026, 1, 14, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "Permits", 3, new DateTime(2026, 1, 13, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request checking the status of a residential permit.", "Medium", 3, "Permit status was provided to the citizen.", "Resolved", "Permit status inquiry", new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, "BenefitsSupport", 4, new DateTime(2026, 1, 12, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request for help scheduling a benefits support appointment.", "Low", 4, null, "Submitted", "Benefits appointment support", new DateTime(2026, 1, 12, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, "AddressChange", 5, new DateTime(2026, 1, 11, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request to correct a mailing address in records.", "Low", 5, "Request was rejected because required verification was missing.", "Rejected", "Mailing address correction", new DateTime(2026, 1, 13, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, "MotorVehicles", 1, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request asking for clarification about a registration fee.", "Medium", 2, null, "Submitted", "Registration fee clarification", new DateTime(2026, 1, 10, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, "PublicWorks", 2, new DateTime(2026, 1, 9, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request reporting a streetlight outage on a sample block.", "High", 1, null, "InReview", "Streetlight outage", new DateTime(2026, 1, 9, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, "BenefitsSupport", 3, new DateTime(2026, 1, 8, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request for help with benefit document upload steps.", "High", 4, "Citizen received document upload instructions.", "Resolved", "Benefit document upload help", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, "Permits", 4, new DateTime(2026, 1, 7, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request asking about inspection scheduling.", "Medium", 3, null, "Submitted", "Permit inspection question", new DateTime(2026, 1, 7, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, "AddressChange", 5, new DateTime(2026, 1, 6, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request asking whether an address update was processed.", "Medium", 5, null, "InReview", "Address update confirmation", new DateTime(2026, 1, 6, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, "PublicWorks", 1, new DateTime(2026, 1, 5, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request reporting a pothole in a training scenario.", "Urgent", 1, "Repair work order was completed in the demo workflow.", "Resolved", "Pothole repair", new DateTime(2026, 1, 7, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, "MotorVehicles", 2, new DateTime(2026, 1, 4, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request asking about a vehicle title record.", "Medium", 2, "Request was rejected because duplicate demo records were submitted.", "Rejected", "Title record question", new DateTime(2026, 1, 6, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 13, "Permits", 3, new DateTime(2026, 1, 3, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request asking for help completing a permit application.", "High", 3, null, "Submitted", "Permit application help", new DateTime(2026, 1, 3, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 14, "BenefitsSupport", 4, new DateTime(2026, 1, 2, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request asking about eligibility review steps.", "Medium", 4, null, "InReview", "Benefits eligibility question", new DateTime(2026, 1, 2, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 15, "AddressChange", 5, new DateTime(2026, 1, 1, 9, 0, 0, 0, DateTimeKind.Utc), "Demo request reporting a typo in an address record.", "Low", 5, "Address record typo was corrected in the demo workflow.", "Resolved", "Record address typo", new DateTime(2026, 1, 3, 9, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "AgencyNotes",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "NoteText", "ServiceRequestId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 14, 10, 0, 0, 0, DateTimeKind.Utc), "Demo Staff", "Initial staff review started for the demo vehicle request.", 2 },
                    { 2, new DateTime(2026, 1, 14, 10, 0, 0, 0, DateTimeKind.Utc), "Demo Staff", "Citizen was sent a demo permit status update.", 3 },
                    { 3, new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Utc), "Demo Supervisor", "Demo public works team assigned the streetlight request.", 7 },
                    { 4, new DateTime(2026, 1, 9, 10, 0, 0, 0, DateTimeKind.Utc), "Demo Staff", "Document upload instructions were sent in the demo workflow.", 8 },
                    { 5, new DateTime(2026, 1, 7, 10, 0, 0, 0, DateTimeKind.Utc), "Demo Staff", "Address update request moved to staff review.", 10 },
                    { 6, new DateTime(2026, 1, 6, 10, 0, 0, 0, DateTimeKind.Utc), "Demo Supervisor", "Repair work order was marked complete in demo data.", 11 },
                    { 7, new DateTime(2026, 1, 3, 10, 0, 0, 0, DateTimeKind.Utc), "Demo Staff", "Eligibility question routed for demo staff review.", 14 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AgencyNotes_ServiceRequestId",
                table: "AgencyNotes",
                column: "ServiceRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestCategories_Name",
                table: "RequestCategories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_CitizenId",
                table: "ServiceRequests",
                column: "CitizenId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRequests_RequestCategoryId",
                table: "ServiceRequests",
                column: "RequestCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgencyNotes");

            migrationBuilder.DropTable(
                name: "ServiceRequests");

            migrationBuilder.DropTable(
                name: "Citizens");

            migrationBuilder.DropTable(
                name: "RequestCategories");
        }
    }
}
