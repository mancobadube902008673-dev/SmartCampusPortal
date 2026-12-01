using System.ComponentModel.DataAnnotations;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Dtos;

public class AnnouncementInputDto
{
    [Required, StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(3000, MinimumLength = 5)]
    public string Body { get; set; } = string.Empty;

    public AnnouncementAudience Audience { get; set; } = AnnouncementAudience.All;

    public DateTime? ExpiresAt { get; set; }
}

public class AnnouncementDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public AnnouncementAudience Audience { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class NotificationDto
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? ServiceRequestId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DashboardDto
{
    public int TotalRequests { get; set; }
    public Dictionary<string, int> ByStatus { get; set; } = new Dictionary<string, int>();
    public Dictionary<string, int> ByCategory { get; set; } = new Dictionary<string, int>();
    public int ActiveUrgentRequests { get; set; }
    public double? AverageRating { get; set; }
    public double? AverageResolutionHours { get; set; }
}
