namespace SmartCampusPortal.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Student = "Student";
    public const string AdminOrStaff = "Admin,Staff";
}

public enum RequestCategory { Maintenance, ITSupport, Library, Hostel, Transport, Other }

public enum RequestPriority { Low, Medium, High, Urgent }

public enum RequestStatus { Open, InProgress, Resolved, Closed, Rejected }

public enum AnnouncementAudience { All, Students, Staff }
