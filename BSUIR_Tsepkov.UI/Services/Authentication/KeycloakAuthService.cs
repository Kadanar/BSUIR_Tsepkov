using System.Net;
using System.Net.Http.Json;
using BSUIR_Tsepkov.UI.Models;
using Microsoft.Extensions.Options;

namespace BSUIR_Tsepkov.UI.Services.Authentication
{
    public class KeycloakAuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ITokenAccessor _tokenAccessor;
        private readonly KeycloakData _keycloakData;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _contextAccessor;

        public KeycloakAuthService(HttpClient httpClient, ITokenAccessor tokenAccessor, IOptions<KeycloakData> options,
            IWebHostEnvironment env, IHttpContextAccessor contextAccessor)
        {
            _httpClient = httpClient;
            _tokenAccessor = tokenAccessor;
            _keycloakData = options.Value;
            _env = env;
            _contextAccessor = contextAccessor;
        }

        public async Task<(bool Result, string ErrorMessage)> RegisterUserAsync(string email, string password, IFormFile? avatar)
        {
            // Сохранить аватар в папку wwwroot/images/avatars
            string? avatarPath = null;
            string? avatarUrl = null;
            if (avatar is not null && avatar.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "images", "avatars");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(avatar.FileName)}";
                avatarPath = Path.Combine(folder, fileName);
                await using (var stream = File.Create(avatarPath))
                {
                    await avatar.CopyToAsync(stream);
                }
                var request = _contextAccessor.HttpContext!.Request;
                avatarUrl = $"{request.Scheme}://{request.Host}/images/avatars/{fileName}";
            }

            var newUser = new
            {
                email,
                username = email,
                enabled = true,
                emailVerified = true,
                attributes = avatarUrl is null
                    ? new Dictionary<string, string[]>()
                    : new Dictionary<string, string[]> { ["avatar"] = new[] { avatarUrl } },
                credentials = new[] { new { type = "password", value = password, temporary = false } }
            };

            // Конечная точка регистрации пользователя: POST /admin/realms/{realm}/users
            var requestUri = $"{_keycloakData.Host}/admin/realms/{_keycloakData.Realm}/users";

            HttpResponseMessage response;
            try
            {
                await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient);
                response = await _httpClient.PostAsJsonAsync(requestUri, newUser);
            }
            catch (HttpRequestException ex)
            {
                DeleteFile(avatarPath);
                return (false, $"Сервер аутентификации недоступен: {ex.Message}");
            }

            if (response.IsSuccessStatusCode) return (true, string.Empty);

            DeleteFile(avatarPath);
            return response.StatusCode == HttpStatusCode.Conflict
                ? (false, "Пользователь с таким e-mail уже зарегистрирован")
                : (false, $"Ошибка регистрации: {response.StatusCode}");
        }

        private static void DeleteFile(string? path)
        {
            if (path is not null && File.Exists(path)) File.Delete(path);
        }
    }
}
