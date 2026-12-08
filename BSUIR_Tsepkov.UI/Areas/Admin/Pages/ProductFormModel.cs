using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BSUIR_Tsepkov.UI.Areas.Admin.Pages
{
    /// <summary>
    /// Общая часть моделей страниц создания и редактирования товара
    /// </summary>
    public abstract class ProductFormModel : PageModel
    {
        protected readonly IProductService ProductService;
        private readonly ICategoryService _categoryService;

        protected ProductFormModel(IProductService productService, ICategoryService categoryService)
        {
            ProductService = productService;
            _categoryService = categoryService;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        [BindProperty]
        public IFormFile? Image { get; set; }

        public SelectList Categories { get; set; } = default!;

        protected async Task LoadCategoriesAsync()
        {
            var response = await _categoryService.GetCategoryListAsync();
            Categories = new SelectList(response.Data ?? new List<Category>(), "Id", "Name");
        }
    }
}
