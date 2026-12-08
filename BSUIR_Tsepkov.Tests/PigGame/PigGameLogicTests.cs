using BSUIR_Tsepkov.PigGame.Game;
using BSUIR_Tsepkov.PigGame.Shared;

namespace BSUIR_Tsepkov.Tests.PigGame
{
    public class PigGameLogicTests
    {
        /// <summary>
        /// Кость, выдающая заранее заданные значения
        /// </summary>
        private class FakeDice : IDice
        {
            private readonly Queue<int> _values;
            public FakeDice(params int[] values) => _values = new Queue<int>(values);
            public int Roll() => _values.Dequeue();
        }

        private static PigGameLogic StartedGame(IDice dice, int target = 100)
        {
            var game = new PigGameLogic("g1", "Стол", dice, target);
            game.AddPlayer("a", "Миша");
            game.AddPlayer("b", "Аня");
            game.Start("a");
            return game;
        }

        [Fact]
        public void Start_OnePlayer_Throws()
        {
            var game = new PigGameLogic("g1", "Стол", new FakeDice());
            game.AddPlayer("a", "Миша");

            Assert.Throws<InvalidOperationException>(() => game.Start("a"));
        }

        [Fact]
        public void Start_NotHost_Throws()
        {
            var game = new PigGameLogic("g1", "Стол", new FakeDice());
            game.AddPlayer("a", "Миша");
            game.AddPlayer("b", "Аня");

            Assert.Throws<InvalidOperationException>(() => game.Start("b"));
        }

        [Fact]
        public void AddPlayer_SameName_Throws()
        {
            var game = new PigGameLogic("g1", "Стол", new FakeDice());
            game.AddPlayer("a", "Миша");

            Assert.Throws<InvalidOperationException>(() => game.AddPlayer("b", "миша"));
        }

        [Fact]
        public void Roll_NotYourTurn_Throws()
        {
            var game = StartedGame(new FakeDice(4));

            Assert.Throws<InvalidOperationException>(() => game.Roll("b"));
        }

        [Fact]
        public void Roll_NotOne_AddsToTurnScore()
        {
            var game = StartedGame(new FakeDice(4, 5));

            game.Roll("a");
            game.Roll("a");

            var state = game.GetState();
            Assert.Equal(9, state.TurnScore);
            Assert.Equal(0, state.CurrentPlayerIndex);
        }

        [Fact]
        public void Roll_One_LosesTurnScoreAndPassesTurn()
        {
            var game = StartedGame(new FakeDice(6, 1));

            game.Roll("a");
            game.Roll("a");

            var state = game.GetState();
            Assert.Equal(0, state.TurnScore);
            Assert.Equal(0, state.Players[0].TotalScore);
            Assert.Equal(1, state.CurrentPlayerIndex);
        }

        [Fact]
        public void Hold_SavesTurnScoreAndPassesTurn()
        {
            var game = StartedGame(new FakeDice(5, 4));

            game.Roll("a");
            game.Roll("a");
            game.Hold("a");

            var state = game.GetState();
            Assert.Equal(9, state.Players[0].TotalScore);
            Assert.Equal(1, state.CurrentPlayerIndex);
        }

        [Fact]
        public void Roll_ReachTarget_FinishesGame()
        {
            var game = StartedGame(new FakeDice(6, 6), target: 10);

            game.Roll("a");
            game.Roll("a");

            var state = game.GetState();
            Assert.Equal(GameStatus.Finished, state.Status);
            Assert.Equal("Миша", state.WinnerName);
            Assert.Equal(12, state.Players[0].TotalScore);
        }

        [Fact]
        public void RemovePlayer_LastOpponentLeaves_RemainingPlayerWins()
        {
            var game = StartedGame(new FakeDice());

            game.RemovePlayer("a");

            var state = game.GetState();
            Assert.Equal(GameStatus.Finished, state.Status);
            Assert.Equal("Аня", state.WinnerName);
        }

        [Fact]
        public void GameManager_KeepsSeveralGames()
        {
            var manager = new GameManager(new FakeDice());

            var first = manager.CreateGame("Стол 1");
            var second = manager.CreateGame("Стол 2");
            first.AddPlayer("a", "Миша");
            second.AddPlayer("b", "Аня");

            Assert.Equal(2, manager.GetGameList().Count);
            Assert.NotEqual(first.GameId, second.GameId);
            Assert.Same(second, manager.GetGamesWithPlayer("b").Single());
        }
    }
}
