namespace AuthGuard.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePrivilege> RolePrivileges { get; set; } = new List<RolePrivilege>();

    public static Role Create(string name, string description)
    {
        return new Role { Name = name, Description = description };
    }

    public void Update(string name, string description)
    {
        Name = name;
        Description = description;
    }
}

