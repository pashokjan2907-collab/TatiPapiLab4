namespace TatiPapi.Core.Services;

public class OrderService
{
    private readonly IProductRepository _productRepository;
    private readonly ITelegramNotifier _telegramNotifier;

    public OrderService(IProductRepository productRepository, ITelegramNotifier telegramNotifier)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _telegramNotifier = telegramNotifier ?? throw new ArgumentNullException(nameof(telegramNotifier));
    }

    public async Task<Order> CreateOrderAsync(string telegramId, List<(int productId, int quantity)> items)
    {
        if (string.IsNullOrWhiteSpace(telegramId))
            throw new ArgumentException("Telegram ID обязателен", nameof(telegramId));

        if (items == null || items.Count == 0)
            throw new ArgumentException("Заказ должен содержать хотя бы один товар", nameof(items));

        var order = new Order { CustomerTelegramId = telegramId };

        foreach (var (productId, quantity) in items)
        {
            if (quantity <= 0)
                throw new ArgumentException($"Количество товара {productId} должно быть больше 0");

            var product = _productRepository.GetById(productId)
                ?? throw new InvalidOperationException($"Товар с ID {productId} не найден");

            if (product.Stock < quantity)
                throw new InvalidOperationException($"Недостаточно товара '{product.Name}' на складе. Доступно: {product.Stock}");

            order.Items.Add(new OrderItem { Product = product, Quantity = quantity });
            _productRepository.UpdateStock(productId, product.Stock - quantity);
        }

        if (order.TotalAmount > 5000)
            order.Status = OrderStatus.Confirmed; // автоподтверждение крупных заказов
        else
            order.Status = OrderStatus.Pending;

        await _telegramNotifier.SendMessageAsync(telegramId,
            $"Ваш заказ #{order.Id} создан. Сумма: {order.TotalAmount:C}. Статус: {order.Status}");

        return order;
    }

    public async Task ConfirmPaymentAsync(Order order)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Confirmed)
            throw new InvalidOperationException("Нельзя оплатить заказ в текущем статусе");

        order.Status = OrderStatus.Paid;

        await _telegramNotifier.SendMessageAsync(order.CustomerTelegramId,
            $"Оплата заказа принята. Сумма: {order.TotalAmount:C}. Ожидайте сборку.");
    }

    public string GetDiscountMessage(decimal total)
    {
        return total switch
        {
            >= 3000 => "Скидка 10% на следующий заказ!",
            >= 1500 => "Скидка 5% на следующий заказ!",
            _ => "Спасибо за заказ!"
        };
    }
}
