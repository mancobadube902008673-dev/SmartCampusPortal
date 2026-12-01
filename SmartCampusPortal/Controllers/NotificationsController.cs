using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Security;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _service;

    public NotificationsController(INotificationService service) => _service = service;

    /// <summary>My notifications (latest 100). Use unreadOnly=true to filter.</summary>
    [HttpGet]
    public async Task<ActionResult<List<NotificationDto>>> GetMine([FromQuery] bool unreadOnly = false)
        => Ok(await _service.GetMineAsync(User.GetCurrentUser().Id, unreadOnly));

    /// <summary>Number of unread notifications.</summary>
    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> UnreadCount()
        => Ok(await _service.GetUnreadCountAsync(User.GetCurrentUser().Id));

    /// <summary>Mark one notification as read.</summary>
    [HttpPost("{id:int}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkRead(int id)
    {
        await _service.MarkReadAsync(id, User.GetCurrentUser().Id);
        return NoContent();
    }

    /// <summary>Mark all my notifications as read.</summary>
    [HttpPost("read-all")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkAllRead()
    {
        await _service.MarkAllReadAsync(User.GetCurrentUser().Id);
        return NoContent();
    }
}
