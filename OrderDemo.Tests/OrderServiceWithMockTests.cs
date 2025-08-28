using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OrderDemo.Application.Abstractions;
using OrderDemo.Application.Services;
using OrderDemo.Domain.Entities;

namespace OrderDemo.Tests;

[TestClass]
public class OrderServiceWithMockTests
{
    [TestMethod]
    public void CreateOrder_Should_Call_Context_Methods()
    {
        // Arrange
        var mockCtx = new Mock<IApplicationDbContext>(MockBehavior.Strict);
        var capturedOrders = new List<Order>();

        mockCtx.Setup(c => c.AddOrder(It.IsAny<Order>()))
               .Callback<Order>(o => capturedOrders.Add(o));
        mockCtx.Setup(c => c.SaveChanges()).Returns(1);
        mockCtx.Setup(c => c.GetOrders()).Returns(() => capturedOrders);

        var service = new OrderService(mockCtx.Object);

        var p = new Product { Id = 10, Name = "P", Price = 2.5m };

        // Act
        var order = service.CreateOrderWithProducts(new[] { (p, 2), (p, 3) }); // gộp thành qty=5
        var orders = service.GetOrders();

        // Assert
        mockCtx.Verify(c => c.AddOrder(It.IsAny<Order>()), Times.Once);
        mockCtx.Verify(c => c.SaveChanges(), Times.Once);
        mockCtx.Verify(c => c.GetOrders(), Times.Once);

        Assert.AreEqual(1, orders.Count);
        Assert.AreEqual(1, orders[0].Items.Count);
        Assert.AreEqual(5, orders[0].Items[0].Quantity);
        Assert.AreEqual(12.5m, orders[0].TotalPrice); // 5 * 2.5
    }
}
