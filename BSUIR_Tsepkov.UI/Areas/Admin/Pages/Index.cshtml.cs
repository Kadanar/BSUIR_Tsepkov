using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.UI.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BSUIR_Tsepkov.UI.Areas.Admin.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }

        public IList<Product> Products { get; set; } = new List<Product>();
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync(int pageNo = 1)
        {
            var response = await _productService.GetProductListAsync(null, pageNo);
            if (response.Successfull && response.Data is not null)
            {
                Products = response.Data.Items;
                CurrentPage = response.Data.CurrentPage;
                TotalPages = response.Data.TotalPages;
            }
            else
            {
                ErrorMessage = response.ErrorMessage;
            }
        }
    }
}
