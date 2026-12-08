namespace BSUIR_Tsepkov.UI.Services.Authentication
{
    public interface ITokenAccessor
    {
        /// <summary>
        /// Получение JWT-токена
        /// </summary>
        Task<string> GetAccessTokenAsync();

        /// <summary>
        /// Добавление заголовка Authorization: Bearer
        /// </summary>
        /// <param name="httpClient">HttpClient, в который добавляется заголовок</param>
        Task SetAuthorizationHeaderAsync(HttpClient httpClient);
    }
}
