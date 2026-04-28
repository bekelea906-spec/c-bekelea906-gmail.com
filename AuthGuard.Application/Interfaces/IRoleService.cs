using AuthGuard.Domain.DTOs;

namespace AuthGuard.Application.Interfaces;

public interface IRoleService
{
    Task<RoleDto> CreateRoleAsync(string name, string description, string createdBy);
    Task<RoleDto?> GetRoleByIdAsync(long id);
    Task<List<RoleDto>> GetAllRolesAsync();
    Task<RoleDto?> UpdateRoleAsync(long id, string name, string description, string updatedBy);
    Task<bool> DeleteRoleAsync(long id, string deletedBy);
    Task<bool> AssignPrivilegeToRoleAsync(long roleId, long privilegeId, string updatedBy);
    Task<bool> RemovePrivilegeFromRoleAsync(long roleId, long privilegeId);
}
