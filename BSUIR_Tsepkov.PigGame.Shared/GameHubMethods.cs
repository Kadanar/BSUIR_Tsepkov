namespace BSUIR_Tsepkov.PigGame.Shared
{
    /// <summary>
    /// Адрес хаба и имена его методов, вызываемых клиентом
    /// </summary>
    public static class GameHubMethods
    {
        public const string HubUrl = "/gamehub";

        public const string GetGames = nameof(GetGames);
        public const string CreateGame = nameof(CreateGame);
        public const string JoinGame = nameof(JoinGame);
        public const string StartGame = nameof(StartGame);
        public const string Roll = nameof(Roll);
        public const string Hold = nameof(Hold);
        public const string LeaveGame = nameof(LeaveGame);
    }
}
