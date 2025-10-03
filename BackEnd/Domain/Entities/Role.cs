using aDomain.Entities.Commun;

namespace Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; private set; } // e.g., "Admin", "User", "delivery man", 
    public string Description { get; private set; } 

    public Role(string name, string description)
    {
        Name = name;
        Description = description;
    }
}