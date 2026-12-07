using Moq;
using TatiPapi.Core.Models;
using TatiPapi.Core.Services;
using Xunit;

namespace TatiPapi.Tests;

public class OrderServiceTests
{
    private readonly Mock<IProductRepository> _productRepoMock;
    private readonly Mock<ITelegramNotifier> _telegramMock;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _productRepoMock = new Mock<IProductRepository>();
        _telegramMock = new Mock<ITelegramNotifier>();
        _service = new OrderService(_productRepoMock.Object, _telegramMock.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_ValidOrder_CreatesOrderAndNotifies()
    {
        var product = new Product { Id = 1, Name = "Лаваш", Price = 28, Stock = 10 };
        _productRepoMock.Setup(r => r.GetById(1)).Returns(product);

        var order = await _service.CreateOrderAsync("12345", new List<(int, int)> { (1, 2) });

        Assert.Single(order.Items);
        Assert.Equal(56, order.TotalAmount);
        Assert.Equal(OrderStatus.Pending, order.Status);
        _telegramMock.Verify(t => t.SendMessageAsync("12345", It.IsAny<string>()), Times.Once);
        _productRepoMock.Verify(r => r.UpdateStock(1, 8), Times.Once);
    }

    [Fact]
    public async Task CreateOrderAsync_LargeOrder_SetsConfirmedStatus()
    {
        var product = new Product { Id = 4, Name = "Бастурма", Price = 2800, Stock = 10 };
        _productRepoMock.Setup(r => r.GetById(4)).Returns(product);

        var order = await _service.CreateOrderAsync("12345", new List<(int, int)> { (4, 2) });

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(5600, order.TotalAmount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateOrderAsync_InvalidTelegramId_Throws(string telegramId)
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CreateOrderAsync(telegramId, new List<(int, int)> { (1, 1) }));
    }

    [Fact]
    public async Task CreateOrderAsync_EmptyItems_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CreateOrderAsync("12345", new List<(int, int)>()));
    }

    [Fact]
    public async Task CreateOrderAsync_ProductNotFound_Throws()
    {
        _productRepoMock.Setup(r => r.GetById(99)).Returns((Product?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CreateOrderAsync("12345", new List<(int, int)> { (99, 1) }));
    }

    [Fact]
    public async Task CreateOrderAsync_InsufficientStock_Throws()
    {
        var product = new Product { Id = 1, Name = "Лаваш", Stock = 1 };
        _productRepoMock.Setup(r => r.GetById(1)).Returns(product);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CreateOrderAsync("12345", new List<(int, int)> { (1, 5) }));

        Assert.Contains("Недостаточно товара", ex.Message);
    }

    [Fact]
    public async Task CreateOrderAsync_ZeroQuantity_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.CreateOrderAsync("12345", new List<(int, int)> { (1, 0) }));
    }

    [Fact]
    public async Task ConfirmPaymentAsync_ValidOrder_UpdatesStatusAndNotifies()
    {
        var order = new Order { Status = OrderStatus.Pending, CustomerTelegramId = "12345", Items = new() };

        await _service.ConfirmPaymentAsync(order);

        Assert.Equal(OrderStatus.Paid, order.Status);
        _telegramMock.Verify(t => t.SendMessageAsync("12345", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task ConfirmPaymentAsync_NullOrder_Throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.ConfirmPaymentAsync(null!));
    }

    [Fact]
    public async Task ConfirmPaymentAsync_WrongStatus_Throws()
    {
        var order = new Order { Status = OrderStatus.Completed };

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.ConfirmPaymentAsync(order));
    }

    [Theory]
    [InlineData(4000, "Скидка 10%")]
    [InlineData(2000, "Скидка 5%")]
    [InlineData(500, "Спасибо за заказ")]
    public void GetDiscountMessage_ReturnsCorrectMessage(decimal total, string expectedPart)
    {
        var result = _service.GetDiscountMessage(total);
        Assert.Contains(expectedPart, result);
    }
}
