using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Data;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Exceptions;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Services;

public interface INotificationService
{
    /// <summary>Queues notifications on the DbContext. The caller saves changes.</summary>
    void Add(IEnumerable<int> userIds, string message, int? requestId);
    Task<List<NotificationDto>> GetMineAsync(int userId, bool unreadOnly);
    Task<int> GetUnreadCountAsync(int userId);
    Task MarkReadAsync(int notificationId, int userId);
    Task MarkAllReadAsync(int userId);
}

public class NotificationService : INotificationService
{
    private readonly AppDbContext _db;

    public NotificationService(AppDbContext db) => _db = db;

    public void Add(IEnumerable<int> userIds, string message, int? requestId)
    {
        foreach (var id in userIds.Distinct())
        {
            _db.Notifications.Add(new Notification
            {
                UserId = id,
                Message = message.Length > 300 ? message.Substring(0, 300) : message,
                ServiceRequestId = requestId
            });
        }
    }

    public async Task<List<NotificationDto>> GetMineAsync(int userId, bool unreadOnly)
    {
        IQueryable<Notification> query = _db.Notifications.AsNoTracking().Where(n => n.UserId == userId);
        if (unreadOnly) query = query.Where(n => !n.IsRead);

        var items = await query.OrderByDescending(n => n.Id).Take(100).ToListAsync();
        return items.Select(n => new NotificationDto
        {
            Id = n.Id,
            Message = n.Message,
            ServiceRequestId = n.ServiceRequestId,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        }).ToList();
    }

    public Task<int> GetUnreadCountAsync(int userId)
        => _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    public async Task MarkReadAsync(int notificationId, int userId)
    {
        var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId);
        if (n == null) throw new NotFoundException($"Notification {notificationId} was not found.");
        n.IsRead = true;
        await _db.SaveChangesAsync();
    }

    public async Task MarkAllReadAsync(int userId)
    {
        var unread = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var n in unread) n.IsRead = true;
        await _db.SaveChangesAsync();
    }
}
