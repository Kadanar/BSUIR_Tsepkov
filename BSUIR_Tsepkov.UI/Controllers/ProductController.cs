using BSUIR_Tsepkov.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Tsepkov.UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [Route("Catalog")]
        [Route("Catalog/{category}")]
        public async Task<IActionResult> Index(string? category, int pageNo = 1)
        {
            var categoriesResponse = await _categoryService.GetCategoryListAsync();
            if (!categoriesResponse.Successfull)
            {
                return NotFound(categoriesResponse.ErrorMessage);
            }

            var categories = categoriesResponse.Data!;
            ViewData["Categories"] = categories;
            ViewData["CurrentCategory"] = category is null
                ? "Все"
                : categories.FirstOrDefault(c => c.NormalizedName == category)?.Name ?? "Все";
            ViewData["CategoryNormalizedName"] = category;

            var productResponse = await _productService.GetProductListAsync(category, pageNo);
            if (!productResponse.Successfull)
            {
                return NotFound(productResponse.ErrorMessage);
            }

            return View(productResponse.Data);
        }
    }
}
