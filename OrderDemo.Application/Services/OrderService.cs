using OrderDemo.Application.Abstractions;
using OrderDemo.Domain.Entities;

namespace OrderDemo.Application.Services;

public class OrderService
{
    private readonly IApplicationDbContext _context;

    public OrderService(IApplicationDbContext context)
    {
        _context = context;
    }

    public void CreateOrder(Order order)
    {
        // Có thể thêm validate tại đây (ví dụ: order phải có ít nhất 1 item)
        _context.AddOrder(order);
        _context.SaveChanges();
    }

    public IReadOnlyList<Order> GetOrders() => _context.GetOrders();

    // Tiện ích: tạo order và add các product theo (product, qty)
    public Order CreateOrderWithProducts(IEnumerable<(Product product, int qty)> lines)
    {
        var order = new Order();
        foreach (var (product, qty) in lines)
        {
            order.AddProduct(product, qty);
        }
        CreateOrder(order);
        return order;
    }
}
