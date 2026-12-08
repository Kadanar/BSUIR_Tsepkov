using System.Collections.Concurrent;
using BSUIR_Tsepkov.PigGame.Shared;

namespace BSUIR_Tsepkov.PigGame.Game
{
    /// <summary>
    /// Хранилище всех одновременно идущих партий
    /// </summary>
    public class GameManager
    {
        private readonly ConcurrentDictionary<string, PigGameLogic> _games = new();
        private readonly IDice _dice;

        public GameManager(IDice dice)
        {
            _dice = dice;
        }

        public PigGameLogic CreateGame(string gameName)
        {
            var id = Guid.NewGuid().ToString("N")[..8];
            var game = new PigGameLogic(id, gameName, _dice);
            _games[id] = game;
            return game;
        }

        public PigGameLogic GetGame(string gameId)
        {
            return _games.TryGetValue(gameId, out var game)
                ? game
                : throw new InvalidOperationException("Партия не найдена");
        }

        public IEnumerable<PigGameLogic> GetGamesWithPlayer(string connectionId)
        {
            return _games.Values.Where(g => g.HasPlayer(connectionId)).ToList();
        }

        /// <summary>
        /// Удаление партии, в которой не осталось игроков
        /// </summary>
        public void RemoveIfEmpty(PigGameLogic game)
        {
            if (game.PlayersCount == 0) _games.TryRemove(game.GameId, out _);
        }

        public List<GameInfo> GetGameList()
        {
            return _games.Values.Select(g => g.GetInfo()).OrderBy(g => g.GameName).ToList();
        }
    }
}
