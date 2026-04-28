using AuthGuard.Domain.DTOs;

namespace AuthGuard.Application.Interfaces;

public interface IPrivilegeService
{
    Task<PrivilegeDto> CreatePrivilegeAsync(string action, string description, string createdBy);
    Task<PrivilegeDto?> GetPrivilegeByIdAsync(long id);
    Task<List<PrivilegeDto>> GetAllPrivilegesAsync();
    Task<PrivilegeDto?> UpdatePrivilegeAsync(long id, string action, string description, string updatedBy);
    Task<bool> DeletePrivilegeAsync(long id, string deletedBy);
}
