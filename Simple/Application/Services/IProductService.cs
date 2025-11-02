using Simple.Application.Conventer;
using Simple.Application.DTOs;
using Simple.Domain.Repository;

namespace Simple.Application.Services;

public interface IProductService
{
    Task<ProductResponse> AddProductAsync(CreateProductRequest request);
    Task<ProductResponse> UpdateProductAsync(int id ,CreateProductRequest request);

    Task<ProductResponse> DeleteProductAsync(int id);

    Task<IEnumerable<ProductResponse>> GetAllProductAsync();

    Task<ProductResponse?> GetProductByIdAsync(int id);
}

internal sealed class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }
    

    public async Task<ProductResponse> AddProductAsync(CreateProductRequest request)
    {
        try
        {
            if(!request.IsVaild())
                throw new ArgumentException("Invaild Product");

            var category = await _categoryRepository.GetCategoryById(request.CategoryId);
            if (category == null)
                throw new ArgumentException("Invaild Data Categories");
            var productEntity = request.ToEntity();
            await _productRepository.AddProductAsync(productEntity);

            var respons = productEntity.ToRespons();
            return respons;
        }
        catch (Exception ex)
        {

            throw new ArgumentException($"Unexpted Erorr : {ex.Message} ");
        }
    }

    public async Task<ProductResponse> DeleteProductAsync(int id)
    {
        var product = await _productRepository.GetProductByIdAsync(id);
        if (product == null)
            throw new ArgumentException(" Product Not Found");
        await _productRepository.DeleteProductAsync(id);
        var respons = product.ToRespons();
        return respons;

    }

    public async Task<IEnumerable<ProductResponse>> GetAllProductAsync()
    {
        var prouduct =await _productRepository.GetAllProductAsync();
        return prouduct.Select(p => p.ToRespons());
    }

    public async Task<ProductResponse?> GetProductByIdAsync(int id)
    {
        var prouduct = await _productRepository.GetProductByIdAsync(id);
        return prouduct?.ToRespons();
    }

    public async Task<ProductResponse> UpdateProductAsync(int id, CreateProductRequest request)
    {
        if (!request.IsVaild())
            throw new ArgumentException("Invalid Product");

        var product = await _productRepository.GetProductByIdAsync(id);
        if(product == null)
            throw new ArgumentException(" Product Not Found");

        var category = await _categoryRepository.GetCategoryById(request.CategoryId);
        if(category == null)
            throw new ArgumentException(" Category Not Found");

        product.Name = request.Name;
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;

         await _productRepository.UpdateProductAsync(product);

        return product.ToRespons();
    }
}
