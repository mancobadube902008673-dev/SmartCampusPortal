using SmartCampusPortal.Models;
using SmartCampusPortal.Security;

namespace SmartCampusPortal.Data;

public static class DbSeeder
{
    /// <summary>Creates the database and inserts demo data when it is empty.</summary>
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Users.Any()) return;

        var admin = new User { FullName = "Campus Admin", Email = "admin@campus.local", PasswordHash = PasswordService.Hash("Admin@123"), Role = Roles.Admin, Department = "Administration" };
        var staff = new User { FullName = "Rakesh Maintenance", Email = "staff@campus.local", PasswordHash = PasswordService.Hash("Staff@123"), Role = Roles.Staff, Department = "Facilities" };
        var student = new User { FullName = "Demo Student", Email = "student@campus.local", PasswordHash = PasswordService.Hash("Student@123"), Role = Roles.Student, Department = "Computer Engineering" };
        db.Users.AddRange(admin, staff, student);
        db.SaveChanges();

        var now = DateTime.UtcNow;
        var r1 = new ServiceRequest { Title = "Projector not working in Room B-204", Description = "The projector shows no signal even after restarting. Lectures are being affected.", Category = RequestCategory.ITSupport, Priority = RequestPriority.High, Status = RequestStatus.InProgress, Location = "Block B, Room 204", RequesterId = student.Id, AssignedToId = staff.Id, CreatedAt = now.AddDays(-2), UpdatedAt = now.AddDays(-1) };
        var r2 = new ServiceRequest { Title = "Water leakage in hostel corridor", Description = "There is a continuous leak near the second floor washroom causing a slippery floor.", Category = RequestCategory.Hostel, Priority = RequestPriority.Urgent, Status = RequestStatus.Open, Location = "Boys Hostel, Floor 2", RequesterId = student.Id, CreatedAt = now.AddHours(-5), UpdatedAt = now.AddHours(-5) };
        var r3 = new ServiceRequest { Title = "Request for extra copies of Data Structures book", Description = "Only two copies exist for the whole class. Please add more copies to the library.", Category = RequestCategory.Library, Priority = RequestPriority.Low, Status = RequestStatus.Resolved, Location = "Central Library", RequesterId = student.Id, AssignedToId = staff.Id, CreatedAt = now.AddDays(-6), UpdatedAt = now.AddDays(-3), ResolvedAt = now.AddDays(-3) };
        db.ServiceRequests.AddRange(r1, r2, r3);
        db.SaveChanges();

        db.RequestComments.Add(new RequestComment { ServiceRequestId = r1.Id, AuthorId = staff.Id, Text = "Technician has been informed. Will check by tomorrow morning.", CreatedAt = now.AddDays(-1) });

        db.Announcements.AddRange(
            new Announcement { Title = "Welcome to the Smart Campus Portal", Body = "Raise service requests, track their progress and rate the service you received.", Audience = AnnouncementAudience.All, CreatedById = admin.Id },
            new Announcement { Title = "Planned power maintenance", Body = "Electricity will be shut down in Block A on Saturday, 10:00 to 13:00.", Audience = AnnouncementAudience.All, CreatedById = admin.Id, ExpiresAt = now.AddDays(14) },
            new Announcement { Title = "Staff meeting on service SLAs", Body = "All facilities staff please attend the review meeting on Friday at 3 PM.", Audience = AnnouncementAudience.Staff, CreatedById = admin.Id });

        db.Students.AddRange(
            new Student { EnrollmentNumber = "92400100001", FirstName = "Aarav", LastName = "Patel", Email = "aarav.patel@example.com", Department = "Computer Engineering", Semester = 5, DateOfBirth = new DateTime(2004, 3, 14), Cgpa = 8.6 },
            new Student { EnrollmentNumber = "92400100002", FirstName = "Diya", LastName = "Shah", Email = "diya.shah@example.com", Department = "Computer Engineering", Semester = 5, DateOfBirth = new DateTime(2004, 7, 2), Cgpa = 9.1 },
            new Student { EnrollmentNumber = "92400100003", FirstName = "Rohan", LastName = "Mehta", Email = "rohan.mehta@example.com", Department = "Information Technology", Semester = 3, DateOfBirth = new DateTime(2005, 1, 21), Cgpa = 7.8 });

        db.SaveChanges();
    }
}
