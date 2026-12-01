using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Models;
using SmartCampusPortal.Security;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementService _service;

    public AnnouncementsController(IAnnouncementService service) => _service = service;

    /// <summary>Active announcements visible to the signed-in user's role.</summary>
    [HttpGet]
    public async Task<ActionResult<List<AnnouncementDto>>> GetActive()
        => Ok(await _service.GetActiveAsync(User.GetCurrentUser()));

    /// <summary>Publish an announcement (staff or admin).</summary>
    [HttpPost]
    [Authorize(Roles = Roles.AdminOrStaff)]
    [ProducesResponseType(typeof(AnnouncementDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AnnouncementDto>> Create([FromBody] AnnouncementInputDto dto)
    {
        var created = await _service.CreateAsync(dto, User.GetCurrentUser());
        return CreatedAtAction(nameof(GetActive), new { }, created);
    }

    /// <summary>Delete an announcement (admin only).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
