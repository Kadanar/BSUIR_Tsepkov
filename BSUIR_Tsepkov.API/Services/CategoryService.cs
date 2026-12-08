using BSUIR_Tsepkov.API.Data;
using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Tsepkov.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var categories = await _context.Categories.OrderBy(c => c.Id).ToListAsync();
            return ResponseData<List<Category>>.Success(categories);
        }
    }
}
