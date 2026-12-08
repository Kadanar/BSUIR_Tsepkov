# BSUIR_Tsepkov

Работы по дисциплине «Современные платформы прикладной разработки».
Цепков Михаил Дмитриевич, группа 353551.

| Работа | Тег | Что сделано |
|---|---|---|
| КР1 | `KR1` | MVC-приложение: страница-макет, частичные представления меню и информации пользователя, компонент представления корзины, форма на Home/Index |
| КР2 | `KR2` | Библиотека Domain, REST API (EF Core + SQLite) с CRUD, фильтром по категории и постраничной выдачей, каталог в виде карточек, область Admin на Razor Pages |
| ИПР1 | `IPR1` | Keycloak: изменение данных в API только для роли POWER-USER, JWT-токен для обращений UI к API, Login / Logout / Register с аватаром, Serilog-логирование запросов с кодом не 2xx в компоненте Middleware, модульные тесты (xUnit) |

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

Предметная область — зоомагазин «Волчонок»: товары (`Product`) и категории (`Category`).
