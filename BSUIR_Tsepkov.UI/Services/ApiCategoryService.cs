using System.Net.Http.Json;
using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;

namespace BSUIR_Tsepkov.UI.Services
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiCategoryService> _logger;

        public ApiCategoryService(HttpClient httpClient, ILogger<ApiCategoryService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            try
            {
                var result = await _httpClient.GetFromJsonAsync<ResponseData<List<Category>>>("categories");
                return result ?? ResponseData<List<Category>>.Error("Пустой ответ сервера");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения категорий");
                return ResponseData<List<Category>>.Error($"Ошибка получения категорий: {ex.Message}");
            }
        }
    }
}
