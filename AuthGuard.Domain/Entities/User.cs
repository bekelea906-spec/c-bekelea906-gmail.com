using AuthGuard.Domain.Enums;

namespace AuthGuard.Domain.Entities;

public class User : BaseEntity
{
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public bool IsSuperAdmin { get; set; } = false;
    public bool IsAccountLocked { get; set; } = false;
    public string? VerificationToken { get; set; }
    public int LoginAttempts { get; set; } = 0;
    public string? RefreshToken { get; set; }
    public string? ResetPasswordToken { get; set; }
    public DateTime? ResetPasswordTokenExpiry { get; set; }

    // Navigation properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public static User Create(string username, string email, string passwordHash, string passwordSalt, bool isSuperAdmin = false)
    {
        return new User
        {
            UserName = username,
            UserEmail = email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            IsSuperAdmin = isSuperAdmin,
            IsAccountLocked = false,
            LoginAttempts = 0
        };
    }

    public void Update(string username, string email, string? profilePhoto)
    {
        UserName = username;
        UserEmail = email;
        if (profilePhoto != null)
            ProfilePhoto = profilePhoto;
    }

    public void UpdatePassword(string passwordHash, string passwordSalt)
    {
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        RefreshToken = null;
    }

    public void UpdateLoginAttempts(bool isSuccess)
    {
        if (isSuccess)
            LoginAttempts = 0;
        else
        {
            LoginAttempts++;
            if (LoginAttempts >= 5)
                IsAccountLocked = true;
        }
    }
}