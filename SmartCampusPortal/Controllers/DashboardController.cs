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
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service) => _service = service;

    /// <summary>Request statistics. Campus-wide for staff/admin, personal for students.</summary>
    [HttpGet("summary")]
    public async Task<ActionResult<DashboardDto>> Summary()
        => Ok(await _service.GetSummaryAsync(User.GetCurrentUser()));
}
