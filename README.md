# BSUIR_Tsepkov

Работы по дисциплине «Современные платформы прикладной разработки».
Цепков Михаил Дмитриевич, группа 353551.

| Работа | Тег | Что сделано |
|---|---|---|
| КР1 | `KR1` | MVC-приложение: страница-макет, частичные представления меню и информации пользователя, компонент представления корзины, форма на Home/Index |
| КР2 | `KR2` | Библиотека Domain, REST API (EF Core + SQLite) с CRUD, фильтром по категории и постраничной выдачей, каталог в виде карточек, область Admin на Razor Pages |
| ИПР1 | `IPR1` | Keycloak: изменение данных в API только для роли POWER-USER, JWT-токен для обращений UI к API, Login / Logout / Register с аватаром, Serilog-логирование запросов с кодом не 2xx в компоненте Middleware, модульные тесты (xUnit) |
| ИПР2 | `IPR2` | Вариант 2: сетевая игра в кости «Свинья» на Blazor WebAssembly и SignalR (проекты `BSUIR_Tsepkov.PigGame*`) |

## Запуск

Сначала запустить Keycloak (см. [keycloak/README.md](keycloak/README.md)), затем оба проекта в разных терминалах:

```
dotnet run --project BSUIR_Tsepkov.API
dotnet run --project BSUIR_Tsepkov.UI
```

- API: https://localhost:7002 (Swagger: /swagger). База SQLite `zooshop.db` создаётся и заполняется при первом запуске.
- UI: https://localhost:7001
- Keycloak: http://localhost:8080, realm `Tsepkov`

Пользователи: `admin@mail.ru` / `123456` (POWER-USER, доступно «Администрирование»), `user@mail.ru` / `123456`.
Новых пользователей можно зарегистрировать через пункт Register.

Журнал запросов с кодом ответа не 2xx: `BSUIR_Tsepkov.UI/Logs/log-ГГГГММДД.txt`.

Тесты:

```
dotnet test
```

## ИПР2 — игра «Свинья»

```
dotnet run --project BSUIR_Tsepkov.PigGame
```

Игра: https://localhost:7003. Для игры по сети откройте страницу в двух браузерах (или на двух компьютерах).

- `BSUIR_Tsepkov.PigGame` — сервер: бизнес-логика игры (`Game/PigGameLogic.cs`), хранилище партий (`Game/GameManager.cs`), строго типизированный хаб SignalR (`Hubs/GameHub.cs`). Каждая партия — отдельная группа SignalR, поэтому столов может быть несколько одновременно.
- `BSUIR_Tsepkov.PigGame.Client` — клиент на Blazor WebAssembly: бизнес-логика клиента (`Services/GameClient.cs`), игровое поле (`Components/GameBoard.razor`).
- `BSUIR_Tsepkov.PigGame.Shared` — общие модели и интерфейс клиента хаба `IGameClient`.

Правила: игроки по очереди бросают кость и копят очки серии. Выпала единица — очки серии сгорают, ход переходит дальше. «Хватит» — очки серии записываются в счёт. Побеждает тот, кто первым наберёт 100 очков.

Предметная область КР2/ИПР1 — зоомагазин «Волчонок»: товары (`Product`) и категории (`Category`).
