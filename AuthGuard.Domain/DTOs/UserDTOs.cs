using System.ComponentModel.DataAnnotations;

namespace AuthGuard.Domain.DTOs;

public class CreateUserDto
{
    [Required(ErrorMessage = "Username is required")]
    [StringLength(50, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string UserEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = string.Empty;

    public bool IsSuperAdmin { get; set; } = false;
}

public class UpdateUserDto
{
    [StringLength(50, MinimumLength = 3)]
    public string? UserName { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? UserEmail { get; set; }

    public bool? IsSuperAdmin { get; set; }
}

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string NewPassword { get; set; } = string.Empty;
}

public class UserResponseDto
{
    public long Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public bool IsSuperAdmin { get; set; }
    public bool IsAccountLocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<RoleDto> Roles { get; set; } = new();
}

public class RoleDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<PrivilegeDto> Privileges { get; set; } = new();
}

public class PrivilegeDto
{
    public long Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class AssignRoleDto
{
    [Required]
    public long RoleId { get; set; }
}

public class AssignPrivilegeDto
{
    [Required]
    public long PrivilegeId { get; set; }
}

public class LoginDto
{
    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public UserResponseDto User { get; set; } = null!;
}
