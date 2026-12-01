using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Data;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Exceptions;
using SmartCampusPortal.Models;
using SmartCampusPortal.Security;

namespace SmartCampusPortal.Services;

public interface IAnnouncementService
{
    Task<List<AnnouncementDto>> GetActiveAsync(CurrentUser me);
    Task<AnnouncementDto> CreateAsync(AnnouncementInputDto dto, CurrentUser me);
    Task DeleteAsync(int id);
}

public class AnnouncementService : IAnnouncementService
{
    private readonly AppDbContext _db;

    public AnnouncementService(AppDbContext db) => _db = db;

    public async Task<List<AnnouncementDto>> GetActiveAsync(CurrentUser me)
    {
        var now = DateTime.UtcNow;
        IQueryable<Announcement> query = _db.Announcements.AsNoTracking()
            .Include(a => a.CreatedBy)
            .Where(a => a.ExpiresAt == null || a.ExpiresAt > now);

        // Students see "All" + "Students"; staff and admins see "All" + "Staff" (+ "Students" for admins).
        if (me.Role == Roles.Student)
            query = query.Where(a => a.Audience == AnnouncementAudience.All || a.Audience == AnnouncementAudience.Students);
        else if (me.Role == Roles.Staff)
            query = query.Where(a => a.Audience == AnnouncementAudience.All || a.Audience == AnnouncementAudience.Staff);

        var items = await query.OrderByDescending(a => a.Id).ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<AnnouncementDto> CreateAsync(AnnouncementInputDto dto, CurrentUser me)
    {
        if (dto.ExpiresAt.HasValue && dto.ExpiresAt.Value <= DateTime.UtcNow)
            throw new BadRequestException("ExpiresAt must be in the future.");

        var a = new Announcement
        {
            Title = dto.Title.Trim(),
            Body = dto.Body.Trim(),
            Audience = dto.Audience,
            ExpiresAt = dto.ExpiresAt,
            CreatedById = me.Id
        };
        _db.Announcements.Add(a);
        await _db.SaveChangesAsync();

        a.CreatedBy = await _db.Users.AsNoTracking().FirstAsync(u => u.Id == me.Id);
        return ToDto(a);
    }

    public async Task DeleteAsync(int id)
    {
        var a = await _db.Announcements.FirstOrDefaultAsync(x => x.Id == id);
        if (a == null) throw new NotFoundException($"Announcement {id} was not found.");
        _db.Announcements.Remove(a);
        await _db.SaveChangesAsync();
    }

    private static AnnouncementDto ToDto(Announcement a) => new AnnouncementDto
    {
        Id = a.Id,
        Title = a.Title,
        Body = a.Body,
        Audience = a.Audience,
        CreatedByName = a.CreatedBy?.FullName ?? string.Empty,
        CreatedAt = a.CreatedAt,
        ExpiresAt = a.ExpiresAt
    };
}
