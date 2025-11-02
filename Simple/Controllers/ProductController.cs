using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Simple.Application.DTOs;
using Simple.Application.Services;

namespace Simple.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> AddProductAsync(CreateProductRequest request)
        {
            try
            {
                var product = await _productService.AddProductAsync(request);
                return Ok(product);
            }
            catch (ArgumentException ex )
            {

                return BadRequest(ex);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProductAsync(int id, CreateProductRequest request)
        {
            try
            {
                 await _productService.UpdateProductAsync(id, request);
                return NoContent(); ;
            }
            catch (KeyNotFoundException)
            {
                return NotFound(); 
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); 
            }
           
            catch (Exception ex)
            {
              
                return StatusCode(500, "An unexpected error occurred.");
            }

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductAsync(int id)
        {
            try
            {
                
                await _productService.DeleteProductAsync(id);
               
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
               
                return NotFound();
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllProductAsync()
        {
            var product = await _productService.GetAllProductAsync();
            return Ok(product);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductByIdAsync(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                 return NotFound();
            return Ok(product);
        }
    }
}
