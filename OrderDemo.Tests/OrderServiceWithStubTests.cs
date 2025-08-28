using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrderDemo.Domain.Entities;
using OrderDemo.Application.Services;
using OrderDemo.Tests.Stubs;

namespace OrderDemo.Tests;

[TestClass]
public class OrderServiceWithStubTests
{
    [TestMethod]
    public void CreateOrder_Should_Save_Order_And_Sum_Quantity_For_Duplicate_Products()
    {
        // Arrange
        var stubCtx = new StubApplicationDbContext();
        var service = new OrderService(stubCtx);

        var pA = new Product { Id = 1, Name = "Product A", Price = 10.0m };
        var pB = new Product { Id = 2, Name = "Product B", Price = 15.0m };

        // Thêm A x1, B x2, A x3  => A tổng = 4; B = 2
        var lines = new (Product, int)[] { (pA, 1), (pB, 2), (pA, 3) };

        // Act
        var order = service.CreateOrderWithProducts(lines);
        var orders = service.GetOrders();

        // Assert
        Assert.AreEqual(1, orders.Count);

        var saved = orders[0];
        Assert.AreEqual(2, saved.Items.Count, "Chỉ 2 dòng vì A đã gộp số lượng");

        var itemA = saved.Items.Single(i => i.ProductId == pA.Id);
        var itemB = saved.Items.Single(i => i.ProductId == pB.Id);

        Assert.AreEqual(4, itemA.Quantity); // 1 + 3
        Assert.AreEqual(2, itemB.Quantity);

        // Tổng tiền = A: 4*10 + B: 2*15 = 40 + 30 = 70
        Assert.AreEqual(70.0m, saved.TotalPrice);
    }
}
