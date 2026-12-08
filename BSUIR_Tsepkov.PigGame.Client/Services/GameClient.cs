using BSUIR_Tsepkov.PigGame.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace BSUIR_Tsepkov.PigGame.Client.Services
{
    /// <summary>
    /// Бизнес-логика клиента: подключение к хабу, вызов его методов
    /// и хранение последнего полученного состояния игры
    /// </summary>
    public class GameClient : IAsyncDisposable
    {
        private readonly HubConnection _connection;

        public GameClient(NavigationManager navigation)
        {
            _connection = new HubConnectionBuilder()
                .WithUrl(navigation.ToAbsoluteUri(GameHubMethods.HubUrl))
                .Build();

            _connection.On<GameState>(nameof(IGameClient.ReceiveGameState), state =>
            {
                // Состояние приходит всем игрокам группы; если мы вышли — игнорируем
                if (state.Players.Any(p => p.ConnectionId == MyConnectionId))
                {
                    State = state;
                    Error = null;
                    Changed?.Invoke();
                }
            });

            _connection.On<List<GameInfo>>(nameof(IGameClient.ReceiveGameList), games =>
            {
                Games = games;
                Changed?.Invoke();
            });

            _connection.On<string>(nameof(IGameClient.ReceiveError), message =>
            {
                Error = message;
                Changed?.Invoke();
            });

            _connection.Closed += _ =>
            {
                Error = "Соединение с сервером потеряно. Обновите страницу.";
                State = null;
                Changed?.Invoke();
                return Task.CompletedTask;
            };
        }

        // Событие изменения данных — компоненты перерисовываются
        public event Action? Changed;

        public GameState? State { get; private set; }
        public List<GameInfo> Games { get; private set; } = new();
        public string? Error { get; set; }

        public bool IsConnected => _connection.State == HubConnectionState.Connected;
        public string? MyConnectionId => _connection.ConnectionId;

        public PlayerState? CurrentPlayer =>
            State is { Status: GameStatus.InProgress } && State.Players.Count > State.CurrentPlayerIndex
                ? State.Players[State.CurrentPlayerIndex]
                : null;

        public bool IsMyTurn => CurrentPlayer?.ConnectionId == MyConnectionId;

        // Создатель партии — первый игрок в списке
        public bool IsHost => State?.Players.FirstOrDefault()?.ConnectionId == MyConnectionId;

        public bool CanStart => IsHost
            && State is { Status: not GameStatus.InProgress }
            && State.Players.Count >= 2;

        public async Task ConnectAsync()
        {
            if (_connection.State != HubConnectionState.Disconnected) return;
            try
            {
                await _connection.StartAsync();
                await _connection.InvokeAsync(GameHubMethods.GetGames);
            }
            catch (Exception ex)
            {
                Error = $"Не удалось подключиться к серверу: {ex.Message}";
            }
            Changed?.Invoke();
        }

        public Task CreateGameAsync(string gameName, string playerName) =>
            Invoke(GameHubMethods.CreateGame, gameName, playerName);

        public Task JoinGameAsync(string gameId, string playerName) =>
            Invoke(GameHubMethods.JoinGame, gameId, playerName);

        public Task StartAsync() => Invoke(GameHubMethods.StartGame, State!.GameId);

        public Task RollAsync() => Invoke(GameHubMethods.Roll, State!.GameId);

        public Task HoldAsync() => Invoke(GameHubMethods.Hold, State!.GameId);

        public async Task LeaveAsync()
        {
            if (State is null) return;
            var gameId = State.GameId;
            State = null;
            await Invoke(GameHubMethods.LeaveGame, gameId);
            Changed?.Invoke();
        }

        private async Task Invoke(string method, params object[] args)
        {
            try
            {
                await _connection.SendCoreAsync(method, args);
            }
            catch (Exception ex)
            {
                Error = ex.Message;
                Changed?.Invoke();
            }
        }

        public async ValueTask DisposeAsync()
        {
            await _connection.DisposeAsync();
        }
    }
}
