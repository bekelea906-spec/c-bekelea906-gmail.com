using Microsoft.AspNetCore.Mvc;
using AuthGuard.Application.Interfaces;
using AuthGuard.Domain.DTOs;

namespace AuthGuard.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpPost]
    public async Task<ActionResult<RoleDto>> CreateRole([FromBody] RoleDto dto)
    {
        try
        {
            var role = await _roleService.CreateRoleAsync(dto.Name, dto.Description, "System");
            return CreatedAtAction(nameof(GetRoleById), new { id = role.Id }, role);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoleDto>> GetRoleById(long id)
    {
        var role = await _roleService.GetRoleByIdAsync(id);
        if (role == null)
            return NotFound(new { message = "Role not found" });

        return Ok(role);
    }

    [HttpGet]
    public async Task<ActionResult<List<RoleDto>>> GetAllRoles()
    {
        var roles = await _roleService.GetAllRolesAsync();
        return Ok(roles);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RoleDto>> UpdateRole(long id, [FromBody] RoleDto dto)
    {
        try
        {
            var role = await _roleService.UpdateRoleAsync(id, dto.Name, dto.Description, "System");
            if (role == null)
                return NotFound(new { message = "Role not found" });

            return Ok(role);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRole(long id)
    {
        var result = await _roleService.DeleteRoleAsync(id, "System");
        if (!result)
            return NotFound(new { message = "Role not found" });

        return NoContent();
    }

    [HttpPost("{id}/privileges")]
    public async Task<IActionResult> AssignPrivilegeToRole(long id, [FromBody] AssignPrivilegeDto dto)
    {
        var result = await _roleService.AssignPrivilegeToRoleAsync(id, dto.PrivilegeId, "System");
        if (!result)
            return NotFound(new { message = "Role or Privilege not found" });

        return Ok(new { message = "Privilege assigned successfully" });
    }

    [HttpDelete("{roleId}/privileges/{privilegeId}")]
    public async Task<IActionResult> RemovePrivilegeFromRole(long roleId, long privilegeId)
    {
        var result = await _roleService.RemovePrivilegeFromRoleAsync(roleId, privilegeId);
        if (!result)
            return NotFound(new { message = "Privilege assignment not found" });

        return NoContent();
    }
}
