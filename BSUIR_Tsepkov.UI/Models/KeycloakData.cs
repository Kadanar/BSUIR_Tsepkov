namespace BSUIR_Tsepkov.UI.Models
{
    /// <summary>
    /// Параметры подключения к Keycloak (секция "Keycloak" в appsettings.json)
    /// </summary>
    public class KeycloakData
    {
        public string Host { get; set; } = string.Empty;
        public string Realm { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
    }
}
