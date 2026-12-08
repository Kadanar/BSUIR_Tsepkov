namespace BSUIR_Tsepkov.PigGame.Shared
{
    /// <summary>
    /// Методы клиента, которые вызывает сервер (строго типизированный Hub)
    /// </summary>
    public interface IGameClient
    {
        Task ReceiveGameState(GameState state);
        Task ReceiveGameList(List<GameInfo> games);
        Task ReceiveError(string message);
    }
}
