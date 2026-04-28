using Microsoft.EntityFrameworkCore;
using AuthGuard.Application.Interfaces;
using AuthGuard.Domain.DTOs;
using AuthGuard.Domain.Entities;
using AuthGuard.Domain.Enums;
using AuthGuard.Infrastructure.Data;

namespace AuthGuard.Application.Services;

public class PrivilegeService : IPrivilegeService
{
    private readonly ApplicationDbContext _context;

    public PrivilegeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PrivilegeDto> CreatePrivilegeAsync(string action, string description, string createdBy)
    {
        if (await _context.Privileges.AnyAsync(p => p.Action == action))
            throw new InvalidOperationException("Privilege action already exists");

        var privilege = Privilege.Create(action, description);
        privilege.CreatedBy = createdBy;

        _context.Privileges.Add(privilege);
        await _context.SaveChangesAsync();

        return MapToDto(privilege);
    }

    public async Task<PrivilegeDto?> GetPrivilegeByIdAsync(long id)
    {
        var privilege = await _context.Privileges.FindAsync(id);
        return privilege == null ? null : MapToDto(privilege);
    }

    public async Task<List<PrivilegeDto>> GetAllPrivilegesAsync()
    {
        var privileges = await _context.Privileges.ToListAsync();
        return privileges.Select(MapToDto).ToList();
    }

    public async Task<PrivilegeDto?> UpdatePrivilegeAsync(long id, string action, string description, string updatedBy)
    {
        var privilege = await _context.Privileges.FindAsync(id);
        if (privilege == null) return null;

        if (await _context.Privileges.AnyAsync(p => p.Action == action && p.Id != id))
            throw new InvalidOperationException("Privilege action already exists");

        privilege.Update(action, description);
        privilege.UpdatedBy = updatedBy;
        privilege.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(privilege);
    }

    public async Task<bool> DeletePrivilegeAsync(long id, string deletedBy)
    {
        var privilege = await _context.Privileges.FindAsync(id);
        if (privilege == null) return false;

        privilege.RecordStatus = RecordStatus.Deleted;
        privilege.UpdatedBy = deletedBy;
        privilege.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    private static PrivilegeDto MapToDto(Privilege privilege)
    {
        return new PrivilegeDto
        {
            Id = privilege.Id,
            Action = privilege.Action,
            Description = privilege.Description
        };
    }
}