namespace TatiPapi.Core.Models;

public class Order
{
    public int Id { get; set; }
    public string CustomerTelegramId { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Paid,
    Cancelled,
    Completed
}
