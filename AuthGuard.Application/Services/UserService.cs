using Microsoft.EntityFrameworkCore;
using AuthGuard.Application.Interfaces;
using AuthGuard.Domain.DTOs;
using AuthGuard.Domain.Entities;
using AuthGuard.Domain.Enums;
using AuthGuard.Infrastructure.Data;
using System.Security.Cryptography;
using System.Text;

namespace AuthGuard.Application.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserDto dto, string createdBy)
    {
        // Check if user exists
        if (await _context.Users.AnyAsync(u => u.UserName == dto.UserName))
            throw new InvalidOperationException("Username already exists");

        if (await _context.Users.AnyAsync(u => u.UserEmail == dto.UserEmail))
            throw new InvalidOperationException("Email already exists");

        // Create password hash
        var (passwordHash, passwordSalt) = HashPassword(dto.Password);

        var user = User.Create(dto.UserName, dto.UserEmail, passwordHash, passwordSalt, dto.IsSuperAdmin);
        user.CreatedBy = createdBy;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return MapToDto(user);
    }

    public async Task<UserResponseDto?> GetUserByIdAsync(long id)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePrivileges)
                        .ThenInclude(rp => rp.Privilege)
            .FirstOrDefaultAsync(u => u.Id == id);

        return user == null ? null : MapToDto(user);
    }

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePrivileges)
                        .ThenInclude(rp => rp.Privilege)
            .ToListAsync();

        return users.Select(MapToDto).ToList();
    }

    public async Task<UserResponseDto?> UpdateUserAsync(long id, UpdateUserDto dto, string updatedBy)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        if (dto.UserName != null)
        {
            if (await _context.Users.AnyAsync(u => u.UserName == dto.UserName && u.Id != id))
                throw new InvalidOperationException("Username already exists");
            user.UserName = dto.UserName;
        }

        if (dto.UserEmail != null)
        {
            if (await _context.Users.AnyAsync(u => u.UserEmail == dto.UserEmail && u.Id != id))
                throw new InvalidOperationException("Email already exists");
            user.UserEmail = dto.UserEmail;
        }

        if (dto.IsSuperAdmin.HasValue)
            user.IsSuperAdmin = dto.IsSuperAdmin.Value;

        user.UpdatedBy = updatedBy;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetUserByIdAsync(id);
    }

    public async Task<bool> DeleteUserAsync(long id, string deletedBy)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        user.RecordStatus = RecordStatus.Deleted;
        user.UpdatedBy = deletedBy;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ChangePasswordAsync(long id, ChangePasswordDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        // Verify current password
        if (!VerifyPassword(dto.CurrentPassword, user.PasswordHash, user.PasswordSalt))
            throw new InvalidOperationException("Current password is incorrect");

        // Hash new password
        var (newHash, newSalt) = HashPassword(dto.NewPassword);
        user.UpdatePassword(newHash, newSalt);
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignRoleToUserAsync(long userId, long roleId, string updatedBy)
    {
        var user = await _context.Users.FindAsync(userId);
        var role = await _context.Roles.FindAsync(roleId);

        if (user == null || role == null) return false;

        // Check if assignment already exists
        var existingAssignment = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

        if (existingAssignment != null)
        {
            if (existingAssignment.RecordStatus == RecordStatus.Deleted)
            {
                existingAssignment.RecordStatus = RecordStatus.Active;
                existingAssignment.UpdatedBy = updatedBy;
                existingAssignment.UpdatedAt = DateTime.UtcNow;
            }
            else
                return true; // Already assigned
        }
        else
        {
            var userRole = UserRole.Create(userId, roleId);
            userRole.CreatedBy = updatedBy;
            _context.UserRoles.Add(userRole);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveRoleFromUserAsync(long userId, long roleId)
    {
        var userRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

        if (userRole == null) return false;

        userRole.RecordStatus = RecordStatus.Deleted;
        userRole.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    // Helper methods
    private static (string hash, string salt) HashPassword(string password)
    {
        using var hmac = new HMACSHA512();
        var salt = Convert.ToBase64String(hmac.Key);
        var hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
        return (hash, salt);
    }

    private static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        var saltBytes = Convert.FromBase64String(storedSalt);
        using var hmac = new HMACSHA512(saltBytes);
        var computedHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
        return computedHash == storedHash;
    }

    private static UserResponseDto MapToDto(User user)
    {
        return new UserResponseDto
        {
            Id = user.Id,
            UserName = user.UserName,
            UserEmail = user.UserEmail,
            ProfilePhoto = user.ProfilePhoto,
            IsSuperAdmin = user.IsSuperAdmin,
            IsAccountLocked = user.IsAccountLocked,
            CreatedAt = user.CreatedAt,
            Roles = user.UserRoles?
                .Where(ur => ur.RecordStatus == RecordStatus.Active)
                .Select(ur => new RoleDto
                {
                    Id = ur.Role.Id,
                    Name = ur.Role.Name,
                    Description = ur.Role.Description,
                    Privileges = ur.Role.RolePrivileges?
                        .Where(rp => rp.RecordStatus == RecordStatus.Active)
                        .Select(rp => new PrivilegeDto
                        {
                            Id = rp.Privilege.Id,
                            Action = rp.Privilege.Action,
                            Description = rp.Privilege.Description
                        }).ToList() ?? new List<PrivilegeDto>()
                }).ToList() ?? new List<RoleDto>()
        };
    }
}
