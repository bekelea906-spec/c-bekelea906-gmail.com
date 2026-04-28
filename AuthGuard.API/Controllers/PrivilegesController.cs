using Microsoft.AspNetCore.Mvc;
using AuthGuard.Application.Interfaces;
using AuthGuard.Domain.DTOs;

namespace AuthGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrivilegesController : ControllerBase
{
    private readonly IPrivilegeService _privilegeService;

    public PrivilegesController(IPrivilegeService privilegeService)
    {
        _privilegeService = privilegeService;
    }

    [HttpPost]
    public async Task<ActionResult<PrivilegeDto>> CreatePrivilege([FromBody] PrivilegeDto dto)
    {
        try
        {
            var privilege = await _privilegeService.CreatePrivilegeAsync(dto.Action, dto.Description, "System");
            return CreatedAtAction(nameof(GetPrivilegeById), new { id = privilege.Id }, privilege);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PrivilegeDto>> GetPrivilegeById(long id)
    {
        var privilege = await _privilegeService.GetPrivilegeByIdAsync(id);
        if (privilege == null)
            return NotFound(new { message = "Privilege not found" });

        return Ok(privilege);
    }

    [HttpGet]
    public async Task<ActionResult<List<PrivilegeDto>>> GetAllPrivileges()
    {
        var privileges = await _privilegeService.GetAllPrivilegesAsync();
        return Ok(privileges);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PrivilegeDto>> UpdatePrivilege(long id, [FromBody] PrivilegeDto dto)
    {
        try
        {
            var privilege = await _privilegeService.UpdatePrivilegeAsync(id, dto.Action, dto.Description, "System");
            if (privilege == null)
                return NotFound(new { message = "Privilege not found" });

            return Ok(privilege);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePrivilege(long id)
    {
        var result = await _privilegeService.DeletePrivilegeAsync(id, "System");
        if (!result)
            return NotFound(new { message = "Privilege not found" });

        return NoContent();
    }
}
