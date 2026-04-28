namespace AuthGuard.Domain.Entities;

public class UserRole : BaseEntity
{
    public long UserId { get; set; }
    public long RoleId { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Role Role { get; set; } = null!;

    public static UserRole Create(long userId, long roleId)
    {
        return new UserRole { UserId = userId, RoleId = roleId };
    }
}
