using Microsoft.EntityFrameworkCore;
using AuthGuard.Application.Interfaces;
using AuthGuard.Domain.DTOs;
using AuthGuard.Domain.Entities;
using AuthGuard.Domain.Enums;
using AuthGuard.Infrastructure.Data;

namespace AuthGuard.Application.Services;

public class RoleService : IRoleService
{
    private readonly ApplicationDbContext _context;

    public RoleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RoleDto> CreateRoleAsync(string name, string description, string createdBy)
    {
        if (await _context.Roles.AnyAsync(r => r.Name == name))
            throw new InvalidOperationException("Role name already exists");

        var role = Role.Create(name, description);
        role.CreatedBy = createdBy;

        _context.Roles.Add(role);
        await _context.SaveChangesAsync();

        return MapToDto(role);
    }

    public async Task<RoleDto?> GetRoleByIdAsync(long id)
    {
        var role = await _context.Roles
            .Include(r => r.RolePrivileges)
                .ThenInclude(rp => rp.Privilege)
            .FirstOrDefaultAsync(r => r.Id == id);

        return role == null ? null : MapToDto(role);
    }

    public async Task<List<RoleDto>> GetAllRolesAsync()
    {
        var roles = await _context.Roles
            .Include(r => r.RolePrivileges)
                .ThenInclude(rp => rp.Privilege)
            .ToListAsync();

        return roles.Select(MapToDto).ToList();
    }

    public async Task<RoleDto?> UpdateRoleAsync(long id, string name, string description, string updatedBy)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role == null) return null;

        if (await _context.Roles.AnyAsync(r => r.Name == name && r.Id != id))
            throw new InvalidOperationException("Role name already exists");

        role.Update(name, description);
        role.UpdatedBy = updatedBy;
        role.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetRoleByIdAsync(id);
    }

    public async Task<bool> DeleteRoleAsync(long id, string deletedBy)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role == null) return false;

        role.RecordStatus = RecordStatus.Deleted;
        role.UpdatedBy = deletedBy;
        role.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignPrivilegeToRoleAsync(long roleId, long privilegeId, string updatedBy)
    {
        var role = await _context.Roles.FindAsync(roleId);
        var privilege = await _context.Privileges.FindAsync(privilegeId);

        if (role == null || privilege == null) return false;

        var existingAssignment = await _context.RolePrivileges
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PrivilegeId == privilegeId);

        if (existingAssignment != null)
        {
            if (existingAssignment.RecordStatus == RecordStatus.Deleted)
            {
                existingAssignment.RecordStatus = RecordStatus.Active;
                existingAssignment.UpdatedBy = updatedBy;
                existingAssignment.UpdatedAt = DateTime.UtcNow;
            }
            else
                return true;
        }
        else
        {
            var rolePrivilege = RolePrivilege.Create(roleId, privilegeId);
            rolePrivilege.CreatedBy = updatedBy;
            _context.RolePrivileges.Add(rolePrivilege);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemovePrivilegeFromRoleAsync(long roleId, long privilegeId)
    {
        var rolePrivilege = await _context.RolePrivileges
            .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PrivilegeId == privilegeId);

        if (rolePrivilege == null) return false;

        rolePrivilege.RecordStatus = RecordStatus.Deleted;
        rolePrivilege.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    private static RoleDto MapToDto(Role role)
    {
        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            Privileges = role.RolePrivileges?
                .Where(rp => rp.RecordStatus == RecordStatus.Active)
                .Select(rp => new PrivilegeDto
                {
                    Id = rp.Privilege.Id,
                    Action = rp.Privilege.Action,
                    Description = rp.Privilege.Description
                }).ToList() ?? new List<PrivilegeDto>()
        };
    }
}
