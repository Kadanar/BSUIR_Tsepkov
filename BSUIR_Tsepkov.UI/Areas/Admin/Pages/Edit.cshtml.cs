using BSUIR_Tsepkov.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Tsepkov.UI.Areas.Admin.Pages
{
    public class EditModel : ProductFormModel
    {
        public EditModel(IProductService productService, ICategoryService categoryService)
            : base(productService, categoryService) { }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var response = await ProductService.GetProductByIdAsync(id);
            if (!response.Successfull || response.Data is null)
            {
                return NotFound(response.ErrorMessage ?? "Не найдено");
            }
            Product = response.Data;
            await LoadCategoriesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return Page();
            }

            try
            {
                await ProductService.UpdateProductAsync(id, Product, Image);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadCategoriesAsync();
                return Page();
            }
            return RedirectToPage("./Index");
        }
    }
}
