using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Tsepkov.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            // Корзина пока не реализована: выводим нулевые значения
            ViewData["TotalPrice"] = 0m;
            ViewData["Count"] = 0;
            return View();
        }
    }
}
