# Сервер аутентификации Keycloak

Файл `realm-tsepkov.json` содержит готовые настройки, которые импортируются при первом запуске:

- Realm `Tsepkov`, вход по e-mail. В профиле пользователя нет полей FirstName и LastName, добавлен атрибут `avatar`.
- Клиент `TsepkovUiClient` (секрет `tsepkov-ui-client-secret`): Client Authentication, Authorization и Implicit Flow включены. Сервисному аккаунту назначена роль `manage-users`, чтобы приложение могло регистрировать пользователей.
- Мапперы клиента передают в токене атрибут `avatar` и роли пользователя (утверждение `role`).
- Роль `POWER-USER`.
- Пользователи: `admin@mail.ru` / `123456` (роль POWER-USER) и `user@mail.ru` / `123456`.

Консоль администратора: http://localhost:8080 (admin / admin).

## Вариант 1. Docker (Keycloak + PostgreSQL)

```
cd keycloak
docker compose up -d
```

## Вариант 2. Zip-архив и OpenJDK

1. Установить OpenJDK 17 или 21 и PostgreSQL.
2. В PostgreSQL создать базу `keycloak` и пользователя `keycloak` с паролем `keycloak`, выдать ему все права на базу.
3. Скачать и распаковать Keycloak 26: https://www.keycloak.org/downloads
4. В файле `conf/keycloak.conf` раскомментировать и заполнить строки:
   ```
   db=postgres
   db-username=keycloak
   db-password=keycloak
   db-url=jdbc:postgresql://localhost/keycloak
   ```
5. В `start-keycloak.bat` указать путь к Keycloak (`KC_HOME`) и запустить файл.
