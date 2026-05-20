using Gov_Service_Request_Portal.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gov_Service_Request_Portal.Infrastructure.Data;

public class GovServiceDbContext(DbContextOptions<GovServiceDbContext> options) : DbContext(options)
{
    public DbSet<Citizen> Citizens => Set<Citizen>();

    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    public DbSet<AgencyNote> AgencyNotes => Set<AgencyNote>();

    public DbSet<RequestCategory> RequestCategories => Set<RequestCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Citizen>(entity =>
        {
            entity.Property(citizen => citizen.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(citizen => citizen.LastName).HasMaxLength(100).IsRequired();
            entity.Property(citizen => citizen.Email).HasMaxLength(254).IsRequired();
            entity.Property(citizen => citizen.PhoneNumber).HasMaxLength(30);
            entity.Property(citizen => citizen.MailingAddress).HasMaxLength(300);
        });

        modelBuilder.Entity<RequestCategory>(entity =>
        {
            entity.Property(category => category.Name).HasMaxLength(100).IsRequired();
            entity.Property(category => category.Description).HasMaxLength(500);
            entity.HasIndex(category => category.Name).IsUnique();
        });

        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.Property(request => request.Title).HasMaxLength(150).IsRequired();
            entity.Property(request => request.Description).HasMaxLength(2000).IsRequired();
            entity.Property(request => request.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(request => request.Priority).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(request => request.AssignedDepartment).HasMaxLength(100);
            entity.Property(request => request.ResolutionNotes).HasMaxLength(2000);

            entity.HasOne(request => request.Citizen)
                .WithMany(citizen => citizen.ServiceRequests)
                .HasForeignKey(request => request.CitizenId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(request => request.Category)
                .WithMany(category => category.ServiceRequests)
                .HasForeignKey(request => request.RequestCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AgencyNote>(entity =>
        {
            entity.Property(note => note.NoteText).HasMaxLength(2000).IsRequired();
            entity.Property(note => note.CreatedBy).HasMaxLength(100).IsRequired();

            entity.HasOne(note => note.ServiceRequest)
                .WithMany(request => request.AgencyNotes)
                .HasForeignKey(note => note.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        DatabaseSeedData.Apply(modelBuilder);
    }
}
