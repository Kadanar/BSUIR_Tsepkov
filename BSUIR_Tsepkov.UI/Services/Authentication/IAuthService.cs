namespace BSUIR_Tsepkov.UI.Services.Authentication
{
    public interface IAuthService
    {
        /// <summary>
        /// Регистрация нового пользователя в Keycloak
        /// </summary>
        /// <returns>Признак успеха и сообщение об ошибке</returns>
        Task<(bool Result, string ErrorMessage)> RegisterUserAsync(string email, string password, IFormFile? avatar);
    }
}
