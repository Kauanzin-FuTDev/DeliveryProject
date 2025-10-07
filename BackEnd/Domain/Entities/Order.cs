using Domain.Entities.Commun;

namespace Domain.Entities;

public class Order : BaseEntity
{
    public string Description { get; private set; }
}