using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Data;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Models;
using SmartCampusPortal.Security;

namespace SmartCampusPortal.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetSummaryAsync(CurrentUser me);
}

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db) => _db = db;

    /// <summary>Staff/Admin see campus-wide numbers; students see numbers for their own requests.</summary>
    public async Task<DashboardDto> GetSummaryAsync(CurrentUser me)
    {
        var myId = me.Id;
        IQueryable<ServiceRequest> q = _db.ServiceRequests.AsNoTracking();
        if (!me.IsStaff) q = q.Where(r => r.RequesterId == myId);

        var dto = new DashboardDto { TotalRequests = await q.CountAsync() };

        foreach (var s in Enum.GetValues<RequestStatus>()) dto.ByStatus[s.ToString()] = 0;
        foreach (var c in Enum.GetValues<RequestCategory>()) dto.ByCategory[c.ToString()] = 0;

        var rows = await q.Select(r => new { r.Status, r.Category, r.Priority, r.Rating, r.CreatedAt, r.ResolvedAt })
            .ToListAsync();

        foreach (var r in rows)
        {
            dto.ByStatus[r.Status.ToString()]++;
            dto.ByCategory[r.Category.ToString()]++;
        }

        dto.ActiveUrgentRequests = rows.Count(r => r.Priority == RequestPriority.Urgent
            && (r.Status == RequestStatus.Open || r.Status == RequestStatus.InProgress));

        var ratings = rows.Where(r => r.Rating.HasValue).Select(r => r.Rating!.Value).ToList();
        dto.AverageRating = ratings.Count > 0 ? Math.Round(ratings.Average(), 2) : null;

        var hours = rows.Where(r => r.ResolvedAt.HasValue)
            .Select(r => (r.ResolvedAt!.Value - r.CreatedAt).TotalHours).ToList();
        dto.AverageResolutionHours = hours.Count > 0 ? Math.Round(hours.Average(), 1) : null;

        return dto;
    }
}
