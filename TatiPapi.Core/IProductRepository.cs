namespace TatiPapi.Core.Services;

public interface IProductRepository
{
    Product? GetById(int id);
    IEnumerable<Product> GetByCategory(string category);
    void UpdateStock(int productId, int newStock);
}
