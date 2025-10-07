using Domain.Entities.Commun;

namespace Domain.Entities;

public class Order : BaseEntity
{
    private static int OrderNumber { get; set; }
    public string Description { get; private set; }
    public int UserId;
    

    protected Order()
    {
    }

    internal Order( string description,  int userId)
    {
        UserId = userId;
        Description = description;
        OrderNumber++;
    }
    
    
    
}