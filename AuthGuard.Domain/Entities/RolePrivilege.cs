namespace AuthGuard.Domain.Entities;

public class RolePrivilege : BaseEntity
{
    public long RoleId { get; set; }
    public long PrivilegeId { get; set; }

    // Navigation properties
    public virtual Role Role { get; set; } = null!;
    public virtual Privilege Privilege { get; set; } = null!;

    public static RolePrivilege Create(long roleId, long privilegeId)
    {
        return new RolePrivilege { RoleId = roleId, PrivilegeId = privilegeId };
    }
}