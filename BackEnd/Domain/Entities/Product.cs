using Domain.Entities.Commun;
using Domain.Exception;

namespace Domain.Entities;

public class Product : BaseEntity
{
    #region Propreties
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    private int StockQuantity { get; set; }

    #endregion

    #region Constructors
    private Product(){}

    public Product(string name, string description, decimal price, int stockQuantity)
    {
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = 0;
    } 
    #endregion

    #region Methods
    public static Product CreatProduct(string name, string description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || name.Length > 15)
            throw new DomainException("Product name must have at least 3 characters.");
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
    public void UpdateProduct(string name, string description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || name.Length > 15)
            throw new DomainException("Product name must have at least 3 characters.");
        
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        UpdatedAt = DateTime.Now;
    }

    public void SuspendProduct(string? reason)
    {
        if (IsActive == false)
            throw new DomainException("Product is not active.");
        
        IsActive = false;
        SuspendAt = DateTime.Now;
        SuspensionReason =  reason;
    }

    public void ReactivateProduct()
    {
        if (IsActive)
            throw new DomainException("Product is active.");
        IsActive = true;
        SuspendAt = null;
        SuspensionReason = null;
    }

    private void UpdateStock(int quantity)
    {
        if (quantity < 0 && StockQuantity + quantity < 0)
            throw new DomainException("Insufficient stock.");
        StockQuantity += quantity;
    }
    #endregion
}
    
