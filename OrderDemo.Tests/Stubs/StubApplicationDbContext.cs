using OrderDemo.Application.Abstractions;
using OrderDemo.Domain.Entities;

namespace OrderDemo.Tests.Stubs;

public class StubApplicationDbContext : IApplicationDbContext
{
    private readonly List<Order> _orders = new();

    public void AddOrder(Order order)
    {
        // giả Id tự tăng
        if (order.Id == 0)
            order.Id = _orders.Count + 1;

        int nextItemId = 1;
        foreach (var o in _orders)
            nextItemId += o.Items.Count;

        foreach (var it in order.Items)
            if (it.Id == 0) it.Id = nextItemId++;

        _orders.Add(order);
    }

    public IReadOnlyList<Order> GetOrders() => _orders;

    public int SaveChanges() => 1; // giả lập
}
