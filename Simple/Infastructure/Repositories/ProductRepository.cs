using Microsoft.EntityFrameworkCore;
using Simple.Domain.Entities;
using Simple.Domain.Repository;
using Simple.Infastructure.Data;

namespace Simple.Infastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddProductAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        var product =await _context.Products.FindAsync(id);

        if(product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
    public async Task<IEnumerable<Product>> GetAllProductAsync()
    {
        return await _context.Products
            .Include(p =>p.Category).ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync( p => p.Id==id); 
    }

   
    public async Task UpdateProductAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }
}
