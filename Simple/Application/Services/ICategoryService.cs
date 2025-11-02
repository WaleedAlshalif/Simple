using Simple.Application.DTOs;
using Simple.Application.Extension;
using Simple.Domain.Repository;

namespace Simple.Application.Services;

public interface ICategoryService
{
    Task<CategoryResponse> AddCategoriesAsync(CreateCategoryRequest request);
    Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync();
    Task<CategoryResponse> GetCategoriesByIdAsync(int id);
}

internal sealed class CategoryService : ICategoryService
{
    private readonly ICategoryRepository  _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryResponse> AddCategoriesAsync(CreateCategoryRequest request)
    {
        try
        {

            if (!request.IsVaild())
                throw new ArgumentException("Invaild Date");
            var category = request.ToEntity();
            await _categoryRepository.AddCategoryAsync(category);

            var response = category.ToResponse();

            return response;
        }
        catch (Exception ex)
        {

                throw new ArgumentException($" Unexpted Erprr {ex.Message}");
        }
    }

    public async Task<IEnumerable<CategoryResponse>> GetAllCategoriesAsync()
    {
       var category= await _categoryRepository.GetAllCategoryAsync();
        return category.Select(c => c.ToResponse());
    }

    public async Task<CategoryResponse> GetCategoriesByIdAsync(int id)
    {
        var category = await _categoryRepository.GetCategoryById(id);
        return category?.ToResponse();
    }
}