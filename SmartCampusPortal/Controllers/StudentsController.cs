using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Dtos;
using SmartCampusPortal.Models;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers;

/// <summary>Student records (Practical 10 module). Read: staff/admin. Write: admin.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.AdminOrStaff)]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<StudentResponseDto>>> GetAll([FromQuery] StudentQuery query)
        => Ok(await _service.GetAllAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<StudentResponseDto>> Create([FromBody] StudentRequestDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<StudentResponseDto>> Update(int id, [FromBody] StudentRequestDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
