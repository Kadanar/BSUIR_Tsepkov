using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using BSUIR_Tsepkov.UI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace BSUIR_Tsepkov.UI.Services.Authentication
{
    /// <summary>
    /// Токен вошедшего пользователя берётся из его сессии.
    /// Для анонимного пользователя токен запрашивается у Keycloak от имени клиента (client_credentials).
    /// </summary>
    public class KeycloakTokenAccessor : ITokenAccessor
    {
        private readonly KeycloakData _keycloakData;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly HttpClient _httpClient;

        public KeycloakTokenAccessor(IOptions<KeycloakData> options, IHttpContextAccessor contextAccessor, HttpClient httpClient)
        {
            _keycloakData = options.Value;
            _contextAccessor = contextAccessor;
            _httpClient = httpClient;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            var context = _contextAccessor.HttpContext;
            if (context?.User.Identity?.IsAuthenticated == true)
            {
                var userToken = await context.GetTokenAsync("access_token");
                if (!string.IsNullOrEmpty(userToken)) return userToken;
            }

            var requestUri = $"{_keycloakData.Host}/realms/{_keycloakData.Realm}/protocol/openid-connect/token";
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("client_id", _keycloakData.ClientId),
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("client_secret", _keycloakData.ClientSecret)
            });

            var response = await _httpClient.PostAsync(requestUri, content);
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Не удалось получить токен: {response.StatusCode}");
            }

            var json = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            return json!["access_token"]!.GetValue<string>();
        }

        public async Task SetAuthorizationHeaderAsync(HttpClient httpClient)
        {
            var token = await GetAccessTokenAsync();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
