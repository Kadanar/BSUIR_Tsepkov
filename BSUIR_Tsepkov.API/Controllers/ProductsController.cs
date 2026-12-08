using BSUIR_Tsepkov.API.Services;
using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Tsepkov.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products
        // GET: api/products/dog-food?pageNo=2&pageSize=3
        [HttpGet]
        [HttpGet("{category}")]
        public async Task<ActionResult<ResponseData<ListModel<Product>>>> GetProducts(
            string? category, int pageNo = 1, int pageSize = 3)
        {
            var result = await _productService.GetProductListAsync(category, pageNo, pageSize);
            return result.Successfull ? Ok(result) : NotFound(result);
        }

        // GET: api/products/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResponseData<Product>>> GetProduct(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            return result.Successfull ? Ok(result) : NotFound(result);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Policy = "admin")]
        public async Task<ActionResult<ResponseData<Product>>> PostProduct(Product product)
        {
            var result = await _productService.CreateProductAsync(product);
            return CreatedAtAction(nameof(GetProduct), new { id = result.Data!.Id }, result);
        }

        // POST: api/products/5/image
        [HttpPost("{id:int}/image")]
        [Authorize(Policy = "admin")]
        public async Task<ActionResult<ResponseData<string>>> PostImage(int id, IFormFile formFile)
        {
            var result = await _productService.SaveImageAsync(id, formFile);
            return result.Successfull ? Ok(result) : NotFound(result);
        }

        // PUT: api/products/5
        [HttpPut("{id:int}")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            try
            {
                await _productService.UpdateProductAsync(id, product);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ResponseData<Product>.Error(ex.Message));
            }
        }

        // DELETE: api/products/5
        [HttpDelete("{id:int}")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                await _productService.DeleteProductAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ResponseData<Product>.Error(ex.Message));
            }
        }
    }
}
