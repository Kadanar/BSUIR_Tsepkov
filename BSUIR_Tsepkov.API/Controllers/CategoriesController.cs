using BSUIR_Tsepkov.API.Services;
using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Tsepkov.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<ActionResult<ResponseData<List<Category>>>> GetCategories()
        {
            return Ok(await _categoryService.GetCategoryListAsync());
        }
    }
}
