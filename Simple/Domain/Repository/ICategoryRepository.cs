using Simple.Domain.Entities;

namespace Simple.Domain.Repository;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllCategoryAsync();
    Task AddCategoryAsync(Category category);

    Task <Category?> GetCategoryById(int id);   
}
