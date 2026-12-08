using BSUIR_Tsepkov.PigGame.Game;
using BSUIR_Tsepkov.PigGame.Shared;
using Microsoft.AspNetCore.SignalR;

namespace BSUIR_Tsepkov.PigGame.Hubs
{
    /// <summary>
    /// Строго типизированный хаб SignalR. Каждая партия — отдельная группа.
    /// </summary>
    public class GameHub : Hub<IGameClient>
    {
        private readonly GameManager _manager;

        public GameHub(GameManager manager)
        {
            _manager = manager;
        }

        public async Task GetGames()
        {
            await Clients.Caller.ReceiveGameList(_manager.GetGameList());
        }

        public async Task CreateGame(string gameName, string playerName)
        {
            await Execute(async () =>
            {
                CheckName(playerName);
                var game = _manager.CreateGame(string.IsNullOrWhiteSpace(gameName) ? $"Стол {playerName}" : gameName.Trim());
                game.AddPlayer(Context.ConnectionId, playerName.Trim());
                await Groups.AddToGroupAsync(Context.ConnectionId, game.GameId);
                await SendState(game);
                await Clients.All.ReceiveGameList(_manager.GetGameList());
            });
        }

        public async Task JoinGame(string gameId, string playerName)
        {
            await Execute(async () =>
            {
                CheckName(playerName);
                var game = _manager.GetGame(gameId);
                game.AddPlayer(Context.ConnectionId, playerName.Trim());
                await Groups.AddToGroupAsync(Context.ConnectionId, game.GameId);
                await SendState(game);
                await Clients.All.ReceiveGameList(_manager.GetGameList());
            });
        }

        public async Task StartGame(string gameId)
        {
            await Execute(async () =>
            {
                var game = _manager.GetGame(gameId);
                game.Start(Context.ConnectionId);
                await SendState(game);
                await Clients.All.ReceiveGameList(_manager.GetGameList());
            });
        }

        public async Task Roll(string gameId)
        {
            await Execute(async () =>
            {
                var game = _manager.GetGame(gameId);
                game.Roll(Context.ConnectionId);
                await SendState(game);
                if (game.Status == GameStatus.Finished)
                {
                    await Clients.All.ReceiveGameList(_manager.GetGameList());
                }
            });
        }

        public async Task Hold(string gameId)
        {
            await Execute(async () =>
            {
                var game = _manager.GetGame(gameId);
                game.Hold(Context.ConnectionId);
                await SendState(game);
            });
        }

        public async Task LeaveGame(string gameId)
        {
            await Execute(async () =>
            {
                var game = _manager.GetGame(gameId);
                await Leave(game);
            });
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            foreach (var game in _manager.GetGamesWithPlayer(Context.ConnectionId))
            {
                await Leave(game);
            }
            await base.OnDisconnectedAsync(exception);
        }

        private async Task Leave(PigGameLogic game)
        {
            game.RemovePlayer(Context.ConnectionId);
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, game.GameId);
            _manager.RemoveIfEmpty(game);
            await SendState(game);
            await Clients.All.ReceiveGameList(_manager.GetGameList());
        }

        private Task SendState(PigGameLogic game)
        {
            return Clients.Group(game.GameId).ReceiveGameState(game.GetState());
        }

        private static void CheckName(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName))
                throw new InvalidOperationException("Введите имя игрока");
            if (playerName.Trim().Length > 20)
                throw new InvalidOperationException("Имя не длиннее 20 символов");
        }

        // Ошибки бизнес-логики отправляются только вызвавшему клиенту
        private async Task Execute(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (InvalidOperationException ex)
            {
                await Clients.Caller.ReceiveError(ex.Message);
            }
        }
    }
}
