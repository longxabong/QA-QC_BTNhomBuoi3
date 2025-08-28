namespace OrderDemo.Domain.Entities;

public class OrderItem
{
    public int Id { get; set; }

    // Navigation
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }  // snapshot giá tại thời điểm mua

    public decimal LineTotal => UnitPrice * Quantity;
}
