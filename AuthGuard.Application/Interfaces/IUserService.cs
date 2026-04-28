using AuthGuard.Domain.DTOs;

namespace AuthGuard.Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> CreateUserAsync(CreateUserDto dto, string createdBy);
    Task<UserResponseDto?> GetUserByIdAsync(long id);
    Task<List<UserResponseDto>> GetAllUsersAsync();
    Task<UserResponseDto?> UpdateUserAsync(long id, UpdateUserDto dto, string updatedBy);
    Task<bool> DeleteUserAsync(long id, string deletedBy);
    Task<bool> ChangePasswordAsync(long id, ChangePasswordDto dto);
    Task<bool> AssignRoleToUserAsync(long userId, long roleId, string updatedBy);
    Task<bool> RemoveRoleFromUserAsync(long userId, long roleId);
}
