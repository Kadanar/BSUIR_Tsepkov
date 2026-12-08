using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;

namespace BSUIR_Tsepkov.UI.Services
{
    public interface ICategoryService
    {
        /// <summary>
        /// Получение списка всех категорий
        /// </summary>
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
