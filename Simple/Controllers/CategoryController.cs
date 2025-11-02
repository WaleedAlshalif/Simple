using Microsoft.AspNetCore.Mvc;
using Simple.Application.DTOs;
using Simple.Application.Services;

namespace Simple.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpPost]
    public async Task<IActionResult> AddCategory([FromBody] CreateCategoryRequest requestDto)
    {
        try
        {
            var response = await _categoryService.AddCategoriesAsync(requestDto);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var category = await _categoryService.GetCategoriesByIdAsync(id);
        if (category == null)
            return NotFound();

        return Ok(category);
    }
}
