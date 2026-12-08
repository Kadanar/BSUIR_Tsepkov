namespace BSUIR_Tsepkov.API.Models
{
    /// <summary>
    /// Параметры подключения к серверу аутентификации Keycloak
    /// </summary>
    public class AuthServerData
    {
        public string Host { get; set; } = string.Empty;
        public string Realm { get; set; } = string.Empty;
    }
}
