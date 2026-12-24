# FamilyBookStore

## Деплой через Docker Compose и Traefik

На целевом хосте откройте checkout FamilyBookStore на выбранном теге или коммите. Compose берёт исходники и конфигурацию из этого checkout. [GitHub Actions](https://github.com/YureZ25/FamilyBookStore/actions/workflows/build.yml) проверяет Docker-сборку.

На Docker-хосте нужен Traefik с включённым Docker provider, entrypoint `web` и внешней сетью `traefik`. TLS завершает прокси перед Traefik; его адрес должен быть в `forwardedHeaders.trustedIPs` этого entrypoint, иначе ссылки в письмах и redirect URI bkspID получат схему `http`. `docker-compose.deploy.yml` включает `ASPNETCORE_FORWARDEDHEADERS_ENABLED`, чтобы ASP.NET Core использовал исходную схему и IP клиента из заголовков прокси. Порт приложения остаётся внутри Docker, SQL Server доступен только во внутренней сети Compose.

Создайте `app.env` в корне checkout по образцу `.env.example` и ограничьте права на него до `0600`.

- `DB_SA_PASSWORD` — пароль для инициализации SQL Server и проверки его готовности.
- `FBS_SQL_CONNECTION_STRING` — полная строка подключения приложения. Для существующей БД укажите действующий пароль.
- `FBS_HOST` — DNS-имя или LAN-адрес приложения.
- `INITIAL_USER_NAME`, `INITIAL_USER_EMAIL` — первый пользователь, см. [Пользователи и вход](#пользователи-и-вход).
- `SMTP_USERNAME`, `SMTP_PASSWORD` — ящик, с которого уходят письма, и его пароль приложения. По умолчанию это Яндекс, другой сервер задают `SMTP_HOST` и `SMTP_PORT`. Без почты задать или сбросить пароль нельзя, остаётся только bkspID. Тогда оставьте значения пустыми, но не удаляйте `SMTP_PASSWORD`: Compose не запустится без этой переменной.
- `BKSPID_CLIENT_ID` — включает вход через bkspID.

Запустите Compose из корня checkout. Для обновления переключите checkout на новую версию и повторите команду.

```sh
docker compose --env-file app.env -f docker-compose.yml -f docker-compose.deploy.yml up -d --build --wait
docker compose --env-file app.env -f docker-compose.yml -f docker-compose.deploy.yml ps
```

Compose ждёт готовности SQL Server и порта приложения. После запуска откройте `/Auth/Login`.

## Пользователи и вход

Свободной регистрации нет. На старте приложение добавляет первого пользователя из `INITIAL_USER_NAME` и `INITIAL_USER_EMAIL`, если пользователей ещё нет. Дальше любой вошедший пользователь добавляет остальных по никнейму и email или удаляет их на странице «Пользователи». Удалённый теряет доступ сразу, но резидент может снова войти через bkspID, если он включён.

Пароль каждый задаёт себе сам. На странице входа нужно открыть «Первый вход или забыли пароль?» и указать свой email. Если он добавлен, придёт одноразовая ссылка на час.

Вход через [bkspID](https://id.bksp.in) появляется, когда задан `BKSPID_CLIENT_ID`. Он открывает доступ любому резиденту: при первом входе пользователь создаётся сам или привязывается к уже добавленному с тем же подтверждённым email. В Logto нужно приложение без client secret (PKCE) с redirect URI `https://<FBS_HOST>/signin-oidc`.

## Подключение к SQL Server

Compose монтирует `FBS_SQL_CONNECTION_STRING` в контейнер приложения как секрет `/run/secrets/ConnectionStrings__SqlServer`. Контейнер SQL Server получает отдельный секрет из `DB_SA_PASSWORD`. Если приложение подключается как `sa`, укажите в строке подключения действующий пароль этой учётной записи.

SQL Server 2022 запускается в редакции Express с лимитом памяти 768 МиБ по умолчанию. Лимит задаётся через `MSSQL_MEMORY_LIMIT_MB`. На старте приложение создаёт отсутствующую БД `adonet-fbs` и применяет SQL-скрипты. Для создания базы и схемы приложение использует `sa`.

SQL Server хранит данные в томе `sql_data`, приложение хранит ключи cookie в томе `data_protection`. Проект `familybookstore` сохраняет их при обновлении. Для переноса старого развёртывания сделайте резервную копию из прежней БД с bind mount, восстановите её в новой конфигурации и проверьте данные перед отключением старого стека. Для смены пароля `sa` в существующей БД обновите его в SQL Server и синхронизируйте оба секрета Compose.

## Локальный запуск

Создайте локальный `.env` по образцу `.env.example`, `FBS_HOST` можно не заполнять. Dev override запускает отдельный Compose-проект со своими томами и привязывает приложение к `127.0.0.1:8080`. Чтобы выбрать другой порт, задайте `FBS_LOCAL_PORT`.

```sh
docker compose -f docker-compose.yml -f docker-compose.dev.yml up -d --build --wait
```
