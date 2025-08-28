using OrderDemo.Domain.Entities;

namespace OrderDemo.Application.Abstractions;

public interface IApplicationDbContext
{
    void AddOrder(Order order);
    IReadOnlyList<Order> GetOrders();
    int SaveChanges();
}


