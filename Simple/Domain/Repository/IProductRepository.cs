using Simple.Domain.Entities;

namespace Simple.Domain.Repository;

public interface IProductRepository
{
    Task AddProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(int id);

    Task <Product?> GetProductByIdAsync( int id);
    Task <IEnumerable<Product>> GetAllProductAsync();
}
