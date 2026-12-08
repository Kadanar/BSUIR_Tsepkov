using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;

namespace BSUIR_Tsepkov.UI.Services
{
    public interface IProductService
    {
        /// <summary>
        /// Получение списка всех объектов
        /// </summary>
        /// <param name="categoryNormalizedName">нормализованное имя категории для фильтрации</param>
        /// <param name="pageNo">номер страницы списка</param>
        Task<ResponseData<ListModel<Product>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1);

        /// <summary>
        /// Поиск объекта по Id
        /// </summary>
        Task<ResponseData<Product>> GetProductByIdAsync(int id);

        /// <summary>
        /// Обновление объекта
        /// </summary>
        Task UpdateProductAsync(int id, Product product, IFormFile? formFile);

        /// <summary>
        /// Удаление объекта
        /// </summary>
        Task DeleteProductAsync(int id);

        /// <summary>
        /// Создание объекта
        /// </summary>
        Task<ResponseData<Product>> CreateProductAsync(Product product, IFormFile? formFile);
    }
}
