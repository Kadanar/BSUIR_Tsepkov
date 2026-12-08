namespace BSUIR_Tsepkov.PigGame.Shared
{
    /// <summary>
    /// Состояние партии
    /// </summary>
    public enum GameStatus
    {
        WaitingForPlayers,
        InProgress,
        Finished
    }

    /// <summary>
    /// Игрок и его итоговый счёт
    /// </summary>
    public class PlayerState
    {
        public string ConnectionId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int TotalScore { get; set; }
    }

    /// <summary>
    /// Данные игрового поля, которые сервер рассылает всем игрокам партии
    /// </summary>
    public class GameState
    {
        public string GameId { get; set; } = string.Empty;
        public string GameName { get; set; } = string.Empty;
        public GameStatus Status { get; set; }
        public List<PlayerState> Players { get; set; } = new();
        public int CurrentPlayerIndex { get; set; }
        // Очки, набранные в текущей серии бросков
        public int TurnScore { get; set; }
        // Последнее выпавшее значение кости
        public int? LastRoll { get; set; }
        public int TargetScore { get; set; }
        public string? WinnerName { get; set; }
        // Журнал последних событий партии
        public List<string> Log { get; set; } = new();
    }

    /// <summary>
    /// Краткая информация о партии для списка в лобби
    /// </summary>
    public class GameInfo
    {
        public string GameId { get; set; } = string.Empty;
        public string GameName { get; set; } = string.Empty;
        public int PlayersCount { get; set; }
        public GameStatus Status { get; set; }
    }
}
