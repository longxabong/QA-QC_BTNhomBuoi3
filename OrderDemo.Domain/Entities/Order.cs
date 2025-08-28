using System.Linq;

namespace OrderDemo.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    public decimal TotalPrice => Items.Sum(i => i.LineTotal);

    // Gộp số lượng nếu Product đã tồn tại
    public void AddProduct(Product product, int quantity)
    {
        if (quantity <= 0) return;

        var existing = Items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing is null)
        {
            Items.Add(new OrderItem
            {
                ProductId = product.Id,
                Product   = product,
                Quantity  = quantity,
                UnitPrice = product.Price
            });
        }
        else
        {
            existing.Quantity += quantity; // cộng dồn
            // UnitPrice giữ nguyên theo snapshot lúc thêm lần đầu (thường vậy)
        }
    }
}
