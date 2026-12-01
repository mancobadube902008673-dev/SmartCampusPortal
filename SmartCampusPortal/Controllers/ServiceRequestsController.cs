using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Models;
using SmartCampusPortal.Security;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers;

[ApiController]
[Route("api/requests")]
[Authorize]
[Produces("application/json")]
public class ServiceRequestsController : ControllerBase
{
    private readonly IServiceRequestService _service;

    public ServiceRequestsController(IServiceRequestService service) => _service = service;

    /// <summary>List requests. Students see their own; staff and admins see all.</summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<RequestResponseDto>>> GetAll([FromQuery] RequestQuery query)
        => Ok(await _service.GetAllAsync(query, User.GetCurrentUser()));

    /// <summary>Get one request with its comments.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RequestDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RequestDetailDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id, User.GetCurrentUser()));

    /// <summary>Raise a new service request.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(RequestDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<RequestDetailDto>> Create([FromBody] RequestInputDto dto)
    {
        var created = await _service.CreateAsync(dto, User.GetCurrentUser());
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Edit a request (requester or admin, only while Open).</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<RequestDetailDto>> Update(int id, [FromBody] RequestInputDto dto)
        => Ok(await _service.UpdateAsync(id, dto, User.GetCurrentUser()));

    /// <summary>Delete a request (admin, or requester while Open).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id, User.GetCurrentUser());
        return NoContent();
    }

    /// <summary>Change status (staff/admin). Students may only close their Resolved requests.</summary>
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<RequestDetailDto>> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        => Ok(await _service.UpdateStatusAsync(id, dto, User.GetCurrentUser()));

    /// <summary>Assign a request to a staff member (admin only).</summary>
    [HttpPatch("{id:int}/assign")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<RequestDetailDto>> Assign(int id, [FromBody] AssignDto dto)
        => Ok(await _service.AssignAsync(id, dto, User.GetCurrentUser()));

    /// <summary>Add a comment (requester, staff or admin).</summary>
    [HttpPost("{id:int}/comments")]
    public async Task<ActionResult<RequestDetailDto>> AddComment(int id, [FromBody] AddCommentDto dto)
        => Ok(await _service.AddCommentAsync(id, dto, User.GetCurrentUser()));

    /// <summary>Rate the service after the request is Resolved or Closed (requester only).</summary>
    [HttpPost("{id:int}/rating")]
    public async Task<ActionResult<RequestDetailDto>> Rate(int id, [FromBody] RatingDto dto)
        => Ok(await _service.RateAsync(id, dto, User.GetCurrentUser()));
}
