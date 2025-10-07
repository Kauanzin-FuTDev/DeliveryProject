namespace Domain.Entities;

public class OrderItens
{
    public Guid Id { get; set; }
    public required Order OrderId { get; set; }
    public required Product Productid { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}