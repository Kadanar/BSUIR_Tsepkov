using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;

namespace BSUIR_Tsepkov.API.Services
{
    public interface ICategoryService
    {
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
