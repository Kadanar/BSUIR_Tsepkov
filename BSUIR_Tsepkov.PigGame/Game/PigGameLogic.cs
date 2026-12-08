using BSUIR_Tsepkov.PigGame.Shared;

namespace BSUIR_Tsepkov.PigGame.Game
{
    /// <summary>
    /// Бизнес-логика игры «Свинья» (Pig).
    /// Игрок бросает кость сколько угодно раз и копит очки серии.
    /// Выпала единица — очки серии сгорают, ход переходит следующему.
    /// Остановился — очки серии записываются в общий счёт.
    /// Побеждает тот, кто первым наберёт TargetScore очков.
    /// </summary>
    public class PigGameLogic
    {
        public const int MinPlayers = 2;
        public const int MaxPlayers = 6;
        private const int LogSize = 8;

        private readonly IDice _dice;
        private readonly object _sync = new();
        private readonly List<PlayerState> _players = new();
        private readonly List<string> _log = new();

        private int _currentPlayerIndex;
        private int _turnScore;
        private int? _lastRoll;
        private string? _winnerName;

        public PigGameLogic(string gameId, string gameName, IDice dice, int targetScore = 100)
        {
            GameId = gameId;
            GameName = gameName;
            TargetScore = targetScore;
            _dice = dice;
        }

        public string GameId { get; }
        public string GameName { get; }
        public int TargetScore { get; }
        public GameStatus Status { get; private set; } = GameStatus.WaitingForPlayers;

        public int PlayersCount
        {
            get { lock (_sync) return _players.Count; }
        }

        public bool HasPlayer(string connectionId)
        {
            lock (_sync) return _players.Any(p => p.ConnectionId == connectionId);
        }

        /// <summary>
        /// Добавление игрока. Присоединиться можно только до начала партии
        /// </summary>
        public void AddPlayer(string connectionId, string name)
        {
            lock (_sync)
            {
                if (Status == GameStatus.InProgress)
                    throw new InvalidOperationException("Партия уже идёт");
                if (_players.Count >= MaxPlayers)
                    throw new InvalidOperationException($"В партии не может быть больше {MaxPlayers} игроков");
                if (_players.Any(p => p.ConnectionId == connectionId))
                    throw new InvalidOperationException("Вы уже в этой партии");
                if (_players.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("Игрок с таким именем уже есть в партии");

                _players.Add(new PlayerState { ConnectionId = connectionId, Name = name });
                AddLog($"{name} садится за стол");
            }
        }

        /// <summary>
        /// Удаление игрока (вышел из партии или закрыл браузер)
        /// </summary>
        public void RemovePlayer(string connectionId)
        {
            lock (_sync)
            {
                var index = _players.FindIndex(p => p.ConnectionId == connectionId);
                if (index < 0) return;

                var player = _players[index];
                _players.RemoveAt(index);
                AddLog($"{player.Name} выходит из-за стола");

                if (Status != GameStatus.InProgress) return;

                if (_players.Count < MinPlayers)
                {
                    // Остался один игрок — он побеждает
                    Finish(_players.FirstOrDefault()?.Name);
                    return;
                }

                if (index < _currentPlayerIndex)
                {
                    _currentPlayerIndex--;
                }
                else if (index == _currentPlayerIndex)
                {
                    // Ушёл игрок, который ходил: ход переходит следующему
                    _turnScore = 0;
                    _lastRoll = null;
                    if (_currentPlayerIndex >= _players.Count) _currentPlayerIndex = 0;
                }
            }
        }

        /// <summary>
        /// Начало партии. Начать может только создатель (первый игрок)
        /// </summary>
        public void Start(string connectionId)
        {
            lock (_sync)
            {
                if (Status == GameStatus.InProgress)
                    throw new InvalidOperationException("Партия уже идёт");
                if (_players.Count == 0 || _players[0].ConnectionId != connectionId)
                    throw new InvalidOperationException("Начать партию может только её создатель");
                if (_players.Count < MinPlayers)
                    throw new InvalidOperationException($"Нужно не менее {MinPlayers} игроков");

                foreach (var player in _players) player.TotalScore = 0;
                _currentPlayerIndex = 0;
                _turnScore = 0;
                _lastRoll = null;
                _winnerName = null;
                Status = GameStatus.InProgress;
                AddLog($"Партия началась. Первым ходит {_players[0].Name}");
            }
        }

        /// <summary>
        /// Бросок кости текущим игроком
        /// </summary>
        public void Roll(string connectionId)
        {
            lock (_sync)
            {
                var player = CheckTurn(connectionId);
                var value = _dice.Roll();
                _lastRoll = value;

                if (value == 1)
                {
                    AddLog($"{player.Name}: выпала 1, очки серии ({_turnScore}) сгорели");
                    _turnScore = 0;
                    NextPlayer();
                    return;
                }

                _turnScore += value;
                AddLog($"{player.Name}: выпало {value}, в серии {_turnScore}");

                if (player.TotalScore + _turnScore >= TargetScore)
                {
                    player.TotalScore += _turnScore;
                    _turnScore = 0;
                    Finish(player.Name);
                }
            }
        }

        /// <summary>
        /// Текущий игрок прекращает бросать и записывает очки серии
        /// </summary>
        public void Hold(string connectionId)
        {
            lock (_sync)
            {
                var player = CheckTurn(connectionId);
                if (_turnScore == 0)
                    throw new InvalidOperationException("Сначала бросьте кость");

                player.TotalScore += _turnScore;
                AddLog($"{player.Name}: +{_turnScore} в счёт, всего {player.TotalScore}");
                _turnScore = 0;
                NextPlayer();
            }
        }

        /// <summary>
        /// Снимок состояния для отправки клиентам
        /// </summary>
        public GameState GetState()
        {
            lock (_sync)
            {
                return new GameState
                {
                    GameId = GameId,
                    GameName = GameName,
                    Status = Status,
                    Players = _players.Select(p => new PlayerState
                    {
                        ConnectionId = p.ConnectionId,
                        Name = p.Name,
                        TotalScore = p.TotalScore
                    }).ToList(),
                    CurrentPlayerIndex = _currentPlayerIndex,
                    TurnScore = _turnScore,
                    LastRoll = _lastRoll,
                    TargetScore = TargetScore,
                    WinnerName = _winnerName,
                    Log = _log.ToList()
                };
            }
        }

        public GameInfo GetInfo()
        {
            lock (_sync)
            {
                return new GameInfo
                {
                    GameId = GameId,
                    GameName = GameName,
                    PlayersCount = _players.Count,
                    Status = Status
                };
            }
        }

        private PlayerState CheckTurn(string connectionId)
        {
            if (Status != GameStatus.InProgress)
                throw new InvalidOperationException("Партия не идёт");
            var player = _players[_currentPlayerIndex];
            if (player.ConnectionId != connectionId)
                throw new InvalidOperationException("Сейчас не ваш ход");
            return player;
        }

        private void NextPlayer()
        {
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
            AddLog($"Ход переходит к игроку {_players[_currentPlayerIndex].Name}");
        }

        private void Finish(string? winnerName)
        {
            Status = GameStatus.Finished;
            _winnerName = winnerName;
            _turnScore = 0;
            if (winnerName != null) AddLog($"Победитель: {winnerName}!");
        }

        private void AddLog(string message)
        {
            _log.Insert(0, message);
            if (_log.Count > LogSize) _log.RemoveAt(_log.Count - 1);
        }
    }
}
