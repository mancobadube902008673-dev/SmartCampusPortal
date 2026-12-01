using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Data;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Exceptions;
using SmartCampusPortal.Models;
using SmartCampusPortal.Security;

namespace SmartCampusPortal.Services;

public interface IServiceRequestService
{
    Task<PagedResult<RequestResponseDto>> GetAllAsync(RequestQuery query, CurrentUser me);
    Task<RequestDetailDto> GetByIdAsync(int id, CurrentUser me);
    Task<RequestDetailDto> CreateAsync(RequestInputDto dto, CurrentUser me);
    Task<RequestDetailDto> UpdateAsync(int id, RequestInputDto dto, CurrentUser me);
    Task DeleteAsync(int id, CurrentUser me);
    Task<RequestDetailDto> UpdateStatusAsync(int id, UpdateStatusDto dto, CurrentUser me);
    Task<RequestDetailDto> AssignAsync(int id, AssignDto dto, CurrentUser me);
    Task<RequestDetailDto> AddCommentAsync(int id, AddCommentDto dto, CurrentUser me);
    Task<RequestDetailDto> RateAsync(int id, RatingDto dto, CurrentUser me);
}

public class ServiceRequestService : IServiceRequestService
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notify;

    // Allowed status workflow.
    private static readonly Dictionary<RequestStatus, RequestStatus[]> Transitions =
        new Dictionary<RequestStatus, RequestStatus[]>
        {
            [RequestStatus.Open] = new[] { RequestStatus.InProgress, RequestStatus.Resolved, RequestStatus.Rejected },
            [RequestStatus.InProgress] = new[] { RequestStatus.Resolved, RequestStatus.Rejected },
            [RequestStatus.Resolved] = new[] { RequestStatus.Closed, RequestStatus.InProgress },
            [RequestStatus.Closed] = Array.Empty<RequestStatus>(),
            [RequestStatus.Rejected] = Array.Empty<RequestStatus>()
        };

    public ServiceRequestService(AppDbContext db, INotificationService notify)
    {
        _db = db;
        _notify = notify;
    }

    public async Task<PagedResult<RequestResponseDto>> GetAllAsync(RequestQuery q, CurrentUser me)
    {
        var page = q.Page < 1 ? 1 : q.Page;
        var pageSize = q.PageSize < 1 ? 10 : Math.Min(q.PageSize, 100);
        var myId = me.Id;

        IQueryable<ServiceRequest> query = _db.ServiceRequests.AsNoTracking()
            .Include(r => r.Requester)
            .Include(r => r.AssignedTo);

        // Students only ever see their own requests.
        if (!me.IsStaff) query = query.Where(r => r.RequesterId == myId);
        else if (q.AssignedToMe) query = query.Where(r => r.AssignedToId == myId);

        if (q.Status.HasValue) { var v = q.Status.Value; query = query.Where(r => r.Status == v); }
        if (q.Category.HasValue) { var v = q.Category.Value; query = query.Where(r => r.Category == v); }
        if (q.Priority.HasValue) { var v = q.Priority.Value; query = query.Where(r => r.Priority == v); }

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim().ToLower();
            query = query.Where(r => r.Title.ToLower().Contains(s)
                                  || r.Description.ToLower().Contains(s)
                                  || r.Location.ToLower().Contains(s));
        }

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(r => r.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<RequestResponseDto>
        {
            Items = items.Select(r => Fill(new RequestResponseDto(), r)).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<RequestDetailDto> GetByIdAsync(int id, CurrentUser me)
    {
        var r = await _db.ServiceRequests.AsNoTracking()
            .Include(x => x.Requester)
            .Include(x => x.AssignedTo)
            .Include(x => x.Comments).ThenInclude(c => c.Author)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (r == null || (!me.IsStaff && r.RequesterId != me.Id))
            throw new NotFoundException($"Service request {id} was not found.");

        return ToDetail(r);
    }

    public async Task<RequestDetailDto> CreateAsync(RequestInputDto dto, CurrentUser me)
    {
        var now = DateTime.UtcNow;
        var request = new ServiceRequest
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Category = dto.Category,
            Priority = dto.Priority,
            Location = dto.Location.Trim(),
            Status = RequestStatus.Open,
            RequesterId = me.Id,
            CreatedAt = now,
            UpdatedAt = now
        };
        _db.ServiceRequests.Add(request);
        await _db.SaveChangesAsync();   // need the generated Id for the notification

        var myId = me.Id;
        var staffIds = await _db.Users
            .Where(u => (u.Role == Roles.Admin || u.Role == Roles.Staff) && u.Id != myId)
            .Select(u => u.Id).ToListAsync();
        _notify.Add(staffIds, $"New {request.Priority} request #{request.Id}: {request.Title}", request.Id);
        await _db.SaveChangesAsync();

        return await GetByIdAsync(request.Id, me);
    }

    public async Task<RequestDetailDto> UpdateAsync(int id, RequestInputDto dto, CurrentUser me)
    {
        var r = await LoadForAccessAsync(id, me);
        if (r.RequesterId != me.Id && !me.IsAdmin)
            throw new ForbiddenException("Only the requester or an admin can edit this request.");
        if (r.Status != RequestStatus.Open)
            throw new BadRequestException("Only requests that are still Open can be edited.");

        r.Title = dto.Title.Trim();
        r.Description = dto.Description.Trim();
        r.Category = dto.Category;
        r.Priority = dto.Priority;
        r.Location = dto.Location.Trim();
        r.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return await GetByIdAsync(id, me);
    }

    public async Task DeleteAsync(int id, CurrentUser me)
    {
        var r = await LoadForAccessAsync(id, me);
        var isOwnerAndOpen = r.RequesterId == me.Id && r.Status == RequestStatus.Open;
        if (!isOwnerAndOpen && !me.IsAdmin)
            throw new ForbiddenException("Only an admin, or the requester while the request is Open, can delete it.");

        _db.ServiceRequests.Remove(r);
        await _db.SaveChangesAsync();
    }

    public async Task<RequestDetailDto> UpdateStatusAsync(int id, UpdateStatusDto dto, CurrentUser me)
    {
        var r = await LoadForAccessAsync(id, me);
        var from = r.Status;
        var to = dto.Status;

        // Students may only close their own resolved requests.
        if (!me.IsStaff && !(from == RequestStatus.Resolved && to == RequestStatus.Closed))
            throw new ForbiddenException("Students can only close their own Resolved requests.");

        if (!Transitions[from].Contains(to))
            throw new BadRequestException($"A request cannot move from {from} to {to}.");

        var now = DateTime.UtcNow;
        r.Status = to;
        r.UpdatedAt = now;
        if (to == RequestStatus.Resolved) r.ResolvedAt = now;
        if (from == RequestStatus.Resolved && to == RequestStatus.InProgress) r.ResolvedAt = null;

        if (!string.IsNullOrWhiteSpace(dto.Note))
        {
            _db.RequestComments.Add(new RequestComment
            {
                ServiceRequestId = r.Id,
                AuthorId = me.Id,
                Text = $"[Status: {to}] {dto.Note.Trim()}",
                CreatedAt = now
            });
        }

        if (me.IsStaff)
            _notify.Add(new[] { r.RequesterId }, $"Your request #{r.Id} '{r.Title}' is now {to}.", r.Id);
        else if (r.AssignedToId.HasValue)
            _notify.Add(new[] { r.AssignedToId.Value }, $"Request #{r.Id} was closed by the requester.", r.Id);

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id, me);
    }

    public async Task<RequestDetailDto> AssignAsync(int id, AssignDto dto, CurrentUser me)
    {
        var r = await LoadForAccessAsync(id, me);

        var assignee = await _db.Users.FirstOrDefaultAsync(u => u.Id == dto.StaffId);
        if (assignee == null || (assignee.Role != Roles.Staff && assignee.Role != Roles.Admin))
            throw new BadRequestException("StaffId must belong to a Staff or Admin user.");
        if (r.Status == RequestStatus.Closed || r.Status == RequestStatus.Rejected)
            throw new BadRequestException("A closed or rejected request cannot be assigned.");

        r.AssignedToId = assignee.Id;
        if (r.Status == RequestStatus.Open) r.Status = RequestStatus.InProgress;
        r.UpdatedAt = DateTime.UtcNow;

        _notify.Add(new[] { assignee.Id }, $"Request #{r.Id} '{r.Title}' was assigned to you.", r.Id);
        _notify.Add(new[] { r.RequesterId }, $"Your request #{r.Id} was assigned to {assignee.FullName}.", r.Id);

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id, me);
    }

    public async Task<RequestDetailDto> AddCommentAsync(int id, AddCommentDto dto, CurrentUser me)
    {
        var r = await LoadForAccessAsync(id, me);

        _db.RequestComments.Add(new RequestComment
        {
            ServiceRequestId = r.Id,
            AuthorId = me.Id,
            Text = dto.Text.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        r.UpdatedAt = DateTime.UtcNow;

        if (r.RequesterId == me.Id)
        {
            if (r.AssignedToId.HasValue)
                _notify.Add(new[] { r.AssignedToId.Value }, $"New comment from the requester on request #{r.Id}.", r.Id);
        }
        else
        {
            _notify.Add(new[] { r.RequesterId }, $"New comment on your request #{r.Id}.", r.Id);
        }

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id, me);
    }

    public async Task<RequestDetailDto> RateAsync(int id, RatingDto dto, CurrentUser me)
    {
        var r = await LoadForAccessAsync(id, me);
        if (r.RequesterId != me.Id)
            throw new ForbiddenException("Only the requester can rate this request.");
        if (r.Status != RequestStatus.Resolved && r.Status != RequestStatus.Closed)
            throw new BadRequestException("You can rate a request only after it is Resolved or Closed.");

        r.Rating = dto.Rating;
        r.FeedbackText = dto.Feedback?.Trim();
        r.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id, me);
    }

    // ---- helpers -----------------------------------------------------------

    /// <summary>Loads a tracked request. Students get 404 for requests they do not own.</summary>
    private async Task<ServiceRequest> LoadForAccessAsync(int id, CurrentUser me)
    {
        var r = await _db.ServiceRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (r == null || (!me.IsStaff && r.RequesterId != me.Id))
            throw new NotFoundException($"Service request {id} was not found.");
        return r;
    }

    private static T Fill<T>(T dto, ServiceRequest r) where T : RequestResponseDto
    {
        dto.Id = r.Id;
        dto.Title = r.Title;
        dto.Description = r.Description;
        dto.Category = r.Category;
        dto.Priority = r.Priority;
        dto.Status = r.Status;
        dto.Location = r.Location;
        dto.RequesterId = r.RequesterId;
        dto.RequesterName = r.Requester?.FullName ?? string.Empty;
        dto.AssignedToId = r.AssignedToId;
        dto.AssignedToName = r.AssignedTo?.FullName;
        dto.Rating = r.Rating;
        dto.FeedbackText = r.FeedbackText;
        dto.CreatedAt = r.CreatedAt;
        dto.UpdatedAt = r.UpdatedAt;
        dto.ResolvedAt = r.ResolvedAt;
        return dto;
    }

    private static RequestDetailDto ToDetail(ServiceRequest r)
    {
        var d = Fill(new RequestDetailDto(), r);
        d.Comments = r.Comments.OrderBy(c => c.CreatedAt).Select(c => new CommentDto
        {
            Id = c.Id,
            AuthorId = c.AuthorId,
            AuthorName = c.Author?.FullName ?? string.Empty,
            AuthorRole = c.Author?.Role ?? string.Empty,
            Text = c.Text,
            CreatedAt = c.CreatedAt
        }).ToList();
        return d;
    }
}
