using BSUIR_Tsepkov.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Tsepkov.UI.Areas.Admin.Pages
{
    public class CreateModel : ProductFormModel
    {
        public CreateModel(IProductService productService, ICategoryService categoryService)
            : base(productService, categoryService) { }

        public async Task OnGetAsync()
        {
            await LoadCategoriesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return Page();
            }

            var response = await ProductService.CreateProductAsync(Product, Image);
            if (!response.Successfull)
            {
                ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Ошибка");
                await LoadCategoriesAsync();
                return Page();
            }
            return RedirectToPage("./Index");
        }
    }
}
