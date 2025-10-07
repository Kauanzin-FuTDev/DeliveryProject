using Domain.Entities.Commun;
using Domain.Exception;

namespace Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    private int StockQuantity { get; set; }


    private Product(){}

    public Product CreatProduct(string name, string description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");
        if (price <= 0)
            throw new DomainException("Product price must be greater than zero.");


        var product = new Product()
        {
            Name = name,
            Description = description,
            Price = price,
            StockQuantity = stockQuantity,
            CreatedAt = DateTime.Now,
            IsActive = true
        };
       
        
        return product;
    }

    private void UpdateStock(int quantity)
    {
        if (quantity < 0 && StockQuantity + quantity < 0)
            throw new DomainException("Insufficient stock.");
        StockQuantity += quantity;
    }
}
    
