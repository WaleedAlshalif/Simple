using Microsoft.EntityFrameworkCore;
using Simple.Domain.Entities;
using Simple.Domain.Repository;
using Simple.Infastructure.Data;

namespace Simple.Infastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;
     public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddCategoryAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Category>> GetAllCategoryAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public Task<Category?> GetCategoryById(int id)
    {
        return _context.Categories.FirstOrDefaultAsync(c=> c.Id== id);
    }
}
