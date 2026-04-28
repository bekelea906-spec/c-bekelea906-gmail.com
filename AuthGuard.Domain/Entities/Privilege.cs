namespace AuthGuard.Domain.Entities;

public class Privilege : BaseEntity
{
    public string Action { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<RolePrivilege> RolePrivileges { get; set; } = new List<RolePrivilege>();

    public static Privilege Create(string action, string description)
    {
        return new Privilege { Action = action, Description = description };
    }

    public void Update(string action, string description)
    {
        Action = action;
        Description = description;
    }
}
