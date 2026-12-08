using System.Net.Http.Json;
using System.Text;
using BSUIR_Tsepkov.Domain.Entities;
using BSUIR_Tsepkov.Domain.Models;
using BSUIR_Tsepkov.UI.Services.Authentication;

namespace BSUIR_Tsepkov.UI.Services
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiProductService> _logger;
        private readonly ITokenAccessor _tokenAccessor;
        private readonly string _pageSize;

        public ApiProductService(HttpClient httpClient, IConfiguration configuration, ILogger<ApiProductService> logger,
            ITokenAccessor tokenAccessor)
        {
            _httpClient = httpClient;
            _tokenAccessor = tokenAccessor;
            _logger = logger;
            _pageSize = configuration["ItemsPerPage"] ?? "3";
        }

        public async Task<ResponseData<ListModel<Product>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var route = new StringBuilder("products/");
            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                route.Append($"{categoryNormalizedName}/");
            }

            var queryData = new List<KeyValuePair<string, string?>>();
            if (pageNo > 1) queryData.Add(KeyValuePair.Create("pageNo", (string?)pageNo.ToString()));
            if (_pageSize != "3") queryData.Add(KeyValuePair.Create("pageSize", (string?)_pageSize));
            if (queryData.Count > 0) route.Append(QueryString.Create(queryData));

            try
            {
                var response = await _httpClient.GetAsync(route.ToString());
                var result = await response.Content.ReadFromJsonAsync<ResponseData<ListModel<Product>>>();
                return result ?? ResponseData<ListModel<Product>>.Error("Пустой ответ сервера");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения списка товаров");
                return ResponseData<ListModel<Product>>.Error($"Ошибка получения списка товаров: {ex.Message}");
            }
        }

        public async Task<ResponseData<Product>> GetProductByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"products/{id}");
                var result = await response.Content.ReadFromJsonAsync<ResponseData<Product>>();
                return result ?? ResponseData<Product>.Error("Пустой ответ сервера");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения товара {Id}", id);
                return ResponseData<Product>.Error($"Ошибка получения товара: {ex.Message}");
            }
        }

        public async Task<ResponseData<Product>> CreateProductAsync(Product product, IFormFile? formFile)
        {
            await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient);
            var response = await _httpClient.PostAsJsonAsync("products", product);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Объект не создан. Код ответа {Code}", response.StatusCode);
                return ResponseData<Product>.Error($"Объект не добавлен. Ошибка: {response.StatusCode}");
            }

            var result = await response.Content.ReadFromJsonAsync<ResponseData<Product>>();
            if (result?.Data is not null && formFile is not null)
            {
                await SaveImageAsync(result.Data.Id, formFile);
            }
            return result ?? ResponseData<Product>.Error("Пустой ответ сервера");
        }

        public async Task UpdateProductAsync(int id, Product product, IFormFile? formFile)
        {
            await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient);
            var response = await _httpClient.PutAsJsonAsync($"products/{id}", product);
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Объект не изменён. Ошибка: {response.StatusCode}");
            }
            if (formFile is not null)
            {
                await SaveImageAsync(id, formFile);
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient);
            var response = await _httpClient.DeleteAsync($"products/{id}");
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Объект не удалён. Ошибка: {response.StatusCode}");
            }
        }

        private async Task SaveImageAsync(int id, IFormFile formFile)
        {
            using var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(formFile.OpenReadStream());
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
                string.IsNullOrEmpty(formFile.ContentType) ? "application/octet-stream" : formFile.ContentType);
            content.Add(streamContent, "formFile", formFile.FileName);

            var response = await _httpClient.PostAsync($"products/{id}/image", content);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Изображение не сохранено. Код ответа {Code}", response.StatusCode);
            }
        }
    }
}
