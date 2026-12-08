using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;

namespace BSUIR_Tsepkov.API.Services
{
    public interface IProductService
    {
        /// <summary>
        /// Получение страницы списка товаров с фильтрацией по категории
        /// </summary>
        Task<ResponseData<ListModel<Product>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3);

        Task<ResponseData<Product>> GetProductByIdAsync(int id);

        Task UpdateProductAsync(int id, Product product);

        Task DeleteProductAsync(int id);

        Task<ResponseData<Product>> CreateProductAsync(Product product);

        /// <summary>
        /// Сохранение файла изображения товара
        /// </summary>
        /// <returns>Url сохранённого файла</returns>
        Task<ResponseData<string>> SaveImageAsync(int id, IFormFile formFile);
    }
}
