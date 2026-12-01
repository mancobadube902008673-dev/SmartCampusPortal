using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
    public DbSet<RequestComment> RequestComments => Set<RequestComment>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            e.Property(u => u.Email).HasMaxLength(100).IsRequired();
            e.Property(u => u.Role).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<ServiceRequest>(e =>
        {
            e.Property(r => r.Title).HasMaxLength(150).IsRequired();
            e.Property(r => r.Description).HasMaxLength(2000).IsRequired();
            e.Property(r => r.Location).HasMaxLength(100).IsRequired();
            e.Property(r => r.Category).HasConversion<string>().HasMaxLength(30);
            e.Property(r => r.Priority).HasConversion<string>().HasMaxLength(30);
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(30);

            e.HasOne(r => r.Requester).WithMany()
                .HasForeignKey(r => r.RequesterId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.AssignedTo).WithMany()
                .HasForeignKey(r => r.AssignedToId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<RequestComment>(e =>
        {
            e.Property(c => c.Text).HasMaxLength(1000).IsRequired();
            e.HasOne(c => c.ServiceRequest).WithMany(r => r.Comments)
                .HasForeignKey(c => c.ServiceRequestId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Author).WithMany()
                .HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Announcement>(e =>
        {
            e.Property(a => a.Title).HasMaxLength(150).IsRequired();
            e.Property(a => a.Body).HasMaxLength(3000).IsRequired();
            e.Property(a => a.Audience).HasConversion<string>().HasMaxLength(20);
            e.HasOne(a => a.CreatedBy).WithMany()
                .HasForeignKey(a => a.CreatedById).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Notification>(e =>
        {
            e.Property(n => n.Message).HasMaxLength(300).IsRequired();
            e.HasIndex(n => n.UserId);
        });

        modelBuilder.Entity<Student>(e =>
        {
            e.HasIndex(s => s.Email).IsUnique();
            e.HasIndex(s => s.EnrollmentNumber).IsUnique();
            e.Property(s => s.EnrollmentNumber).HasMaxLength(20).IsRequired();
            e.Property(s => s.FirstName).HasMaxLength(50).IsRequired();
            e.Property(s => s.LastName).HasMaxLength(50).IsRequired();
            e.Property(s => s.Email).HasMaxLength(100).IsRequired();
            e.Property(s => s.Department).HasMaxLength(80).IsRequired();
        });
    }
}
