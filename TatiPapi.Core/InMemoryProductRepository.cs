namespace TatiPapi.Core.Services;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Лаваш тонкий", Category = "Выпечка", Price = 28, Stock = 50 },
        new Product { Id = 2, Name = "Брынза", Category = "Сыры", Price = 450, Stock = 20 },
        new Product { Id = 3, Name = "Мацун 0.9л", Category = "Кисломолочная", Price = 150, Stock = 30 },
        new Product { Id = 4, Name = "Бастурма Двин", Category = "Мясные деликатесы", Price = 2800, Stock = 5 }
    };

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public IEnumerable<Product> GetByCategory(string category) =>
        _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

    public void UpdateStock(int productId, int newStock)
    {
        var product = GetById(productId);
        if (product != null)
            product.Stock = newStock;
    }
}
