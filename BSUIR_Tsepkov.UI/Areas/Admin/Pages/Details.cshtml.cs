using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BSUIR_Tsepkov.UI.Areas.Admin.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly IProductService _productService;

        public DetailsModel(IProductService productService)
        {
            _productService = productService;
        }

        public Product Product { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var response = await _productService.GetProductByIdAsync(id);
            if (!response.Successfull || response.Data is null)
            {
                return NotFound(response.ErrorMessage ?? "Не найдено");
            }
            Product = response.Data;
            return Page();
        }
    }
}
